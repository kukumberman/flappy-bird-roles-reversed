using Injection;
using Project.Config;
using UnityEngine;

public sealed class FlappyBirdController : MonoBehaviour
{
    [SerializeField]
    private FlappyBirdView _bird;

    [SerializeField]
    private Transform _heightOrigin;

    private FlappyBirdSettings _gameSettings;
    private RandomizedAudioSource _swingSounds;

    private float _nextJumpTime;

    private float _nextTimeToChangeHeightOrigin;
    private int _lastHeightIndex;

    private float _nextHeightOrigin;
    private bool _isIndicatorActive;

    public FlappyBirdView View => _bird;

    private void OnDrawGizmos()
    {
        if (_gameSettings != null)
        {
            Gizmos.color = Color.black;

            var position = new Vector3(transform.position.x, 0, 0);

            for (int i = 0, length = _gameSettings.BirdHeightPoints.Length; i < length; i++)
            {
                position.y = _gameSettings.BirdHeightPoints[i];
                Gizmos.DrawWireSphere(position, 0.5f);
            }
        }
    }

    public void Initialize(Context context)
    {
        _gameSettings = context.Get<ProjectGameConfig>().GameSettings;

        var levelView = context.Get<LevelView>();
        _swingSounds = levelView.AudioBirdSwing;

        _bird.SetGravity(_gameSettings.BirdGravity);
    }

    public void HandleRotation()
    {
        _bird.HandleRotation(_gameSettings.BirdRotationAmount);
    }

    public void HandleAutoJump()
    {
        if (_bird.transform.position.y < _heightOrigin.position.y)
        {
            if (Time.time > _nextJumpTime)
            {
                _nextJumpTime = Time.time + _gameSettings.BirdAutoJumpDelayInSeconds;
                Jump();
            }
        }
    }

    public void DoReset(bool resetPosition = true)
    {
        if (resetPosition)
        {
            _lastHeightIndex = _gameSettings.StartHeightIndex;
            var height = _gameSettings.BirdHeightPoints[_gameSettings.StartHeightIndex];
            var position = new Vector3(_heightOrigin.position.x, height);
            _heightOrigin.position = position;
            _bird.transform.position = position;
        }
        _bird.ShowEyes(true);
        _bird.ResetRotation();
        _bird.HideIndicatorsImmediately();
        _nextTimeToChangeHeightOrigin = Time.time + _gameSettings.BirdChangeHeightTimeDelay;
    }

    public void HandleHeightOrigin()
    {
        if (Time.time > _nextTimeToChangeHeightOrigin)
        {
            _nextTimeToChangeHeightOrigin = Time.time + _gameSettings.BirdChangeHeightTimeDelay;

            SetHeightOrigin(_nextHeightOrigin);

            _bird.HideIndicators();

            _isIndicatorActive = false;
        }

        if (!_isIndicatorActive && Time.time > _nextTimeToChangeHeightOrigin - 0.5f)
        {
            _isIndicatorActive = true;

            var currentHeight = _nextHeightOrigin;
            CalculateNextHeightOrigin();
            var newHeight = _nextHeightOrigin;

            var indicatorIndex = newHeight > currentHeight ? 0 : 1;
            _bird.ShowIndicator(indicatorIndex);
        }
    }

    private void CalculateNextHeightOrigin()
    {
        if (_lastHeightIndex == 0)
        {
            _lastHeightIndex += 1;
        }
        else if (_lastHeightIndex == _gameSettings.BirdHeightPoints.Length - 1)
        {
            _lastHeightIndex -= 1;
        }
        else
        {
            _lastHeightIndex += Random.Range(0, 1f) > 0.5f ? 1 : -1;
        }

        _nextHeightOrigin = _gameSettings.BirdHeightPoints[_lastHeightIndex];
    }

    private void SetHeightOrigin(float y)
    {
        var pos = _heightOrigin.position;
        pos.y = y;
        _heightOrigin.position = pos;
    }

    private void Jump()
    {
        _bird.Jump(_gameSettings.BirdJumpHeight);

        _swingSounds.PlayRandomSound();
    }
}
