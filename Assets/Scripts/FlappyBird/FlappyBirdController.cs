using System;
using Injection;
using Project.Config;
using UnityEngine;

public sealed class FlappyBirdController : MonoBehaviour
{
    public event Action<CollisionObstacleView, CollisionType> OnCollision;
    public event Action OnLanded;

    private const float kIndicatorVisibleTime = 0.5f;

    [SerializeField]
    private FlappyBirdView _bird;

    private FlappyBirdSettings _gameSettings;
    private RandomizedAudioSource _swingSounds;
    private BoundsManager _bounds;

    private float _nextJumpTime;

    private float _nextTimeToChangeHeightOrigin;
    private int _lastHeightIndex;

    private float _currentHeightOrigin;
    private float _nextHeightOrigin;
    private bool _isIndicatorActive;

    // Dima - used in tutorial (dumb way)
    private float _timer1;

    public bool IsAlive { get; private set; }
    public bool IsGrounded { get; private set; }

    public FlappyBirdView View => _bird;

    private void OnDrawGizmos()
    {
        if (_gameSettings != null)
        {
            Gizmos.color = Color.black;

            var position = new Vector3(transform.position.x, 0, 0);

            for (int i = 0, length = _gameSettings.Bird.HeightPoints.Length; i < length; i++)
            {
                position.y = _gameSettings.Bird.HeightPoints[i];
                Gizmos.DrawWireSphere(position, 0.5f);
            }
        }
    }

    public void Initialize(Context context)
    {
        _gameSettings = context.Get<ProjectGameConfig>().GameSettings;

        var levelView = context.Get<LevelView>();
        _swingSounds = levelView.AudioBirdSwing;

        _bird.SetGravity(_gameSettings.Bird.Gravity);

        _bounds = context.Get<ParallaxManager>().Layers[0].Bounds;

        _bird.OnCollision += Bird_OnCollision;
    }

    public void OnPauseChanged(bool isPaused)
    {
        _bird.OnPauseChanged(isPaused);
    }

    private void Bird_OnCollision(CollisionObstacleView obstacle, CollisionType collisionType)
    {
        if (IsAlive)
        {
            OnCollision.SafeInvoke(obstacle, collisionType);
        }

        if (!IsAlive && collisionType == CollisionType.Ground)
        {
            IsGrounded = true;
            OnLanded.SafeInvoke();
            OnCollision.SafeInvoke(obstacle, collisionType);
        }

        if (collisionType == CollisionType.Pipe)
        {
            IsAlive = false;
        }
    }

    public void HandleRotation()
    {
        _bird.HandleRotation(_gameSettings.Bird.MaxRotationAngle);
    }

    public void HandleAutoJump()
    {
        if (_bird.transform.position.y < _currentHeightOrigin)
        {
            if (Time.time > _nextJumpTime)
            {
                _nextJumpTime = Time.time + _gameSettings.Bird.AutoJumpDelayInSeconds;
                Jump();
            }
        }
    }

    public void DoReset(bool resetHeight = true, bool resetHorizontal = true)
    {
        IsAlive = true;
        IsGrounded = false;

        var pos = _bird.transform.position;

        _lastHeightIndex = _gameSettings.Bird.StartHeightIndex;
        _currentHeightOrigin = _gameSettings.Bird.HeightPoints[_gameSettings.Bird.StartHeightIndex];
        _nextHeightOrigin = _currentHeightOrigin;

        if (resetHeight)
        {
            pos.y = _currentHeightOrigin;
        }

        if (resetHorizontal)
        {
            pos.x = Mathf.Lerp(
                _bounds.Left,
                _bounds.Right,
                _gameSettings.Bird.HorizontalPosition01
            );
        }

        _bird.transform.position = pos;
        _bird.ShowEyes(true);
        _bird.ResetRotation();
        _bird.HideIndicatorsImmediately();
        _isIndicatorActive = false;
        _nextTimeToChangeHeightOrigin = Time.time + _gameSettings.Bird.ChangeHeightTimeDelay;
    }

    public void SetHextHeightOrigin(float y)
    {
        var currentHeight = _nextHeightOrigin;
        _nextHeightOrigin = y;

        var indicatorIndex = _nextHeightOrigin > currentHeight ? 0 : 1;
        _bird.ShowIndicator(indicatorIndex);

        _isIndicatorActive = true;

        // Dima
        _timer1 = kIndicatorVisibleTime;
    }

    public void HandleHeightOrigin()
    {
        if (Time.time > _nextTimeToChangeHeightOrigin)
        {
            _nextTimeToChangeHeightOrigin = Time.time + _gameSettings.Bird.ChangeHeightTimeDelay;
            JumpTowardsHeight();
        }

        if (
            !_isIndicatorActive && Time.time > _nextTimeToChangeHeightOrigin - kIndicatorVisibleTime
        )
        {
            var newHeight = CalculateNextHeightOrigin();
            SetHextHeightOrigin(newHeight);
        }
    }

    public void HandleTimer1()
    {
        if (_timer1 > 0)
        {
            _timer1 -= Time.deltaTime;

            if (_timer1 <= 0)
            {
                JumpTowardsHeight();
            }
        }
    }

    private void JumpTowardsHeight()
    {
        _currentHeightOrigin = _nextHeightOrigin;

        _bird.HideIndicators();
        _isIndicatorActive = false;
    }

    private float CalculateNextHeightOrigin()
    {
        if (_lastHeightIndex == 0)
        {
            _lastHeightIndex += 1;
        }
        else if (_lastHeightIndex == _gameSettings.Bird.HeightPoints.Length - 1)
        {
            _lastHeightIndex -= 1;
        }
        else
        {
            _lastHeightIndex += UnityEngine.Random.Range(0, 1f) > 0.5f ? 1 : -1;
        }

        return _gameSettings.Bird.HeightPoints[_lastHeightIndex];
    }

    private void Jump()
    {
        _bird.Jump(_gameSettings.Bird.JumpHeight);

        _swingSounds.PlayRandomSound();
    }
}
