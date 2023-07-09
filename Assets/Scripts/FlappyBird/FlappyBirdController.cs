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

    private Vector3 _spawnPosition;

    public FlappyBirdView View => _bird;

    private void Awake()
    {
        _spawnPosition = _heightOrigin.position;
    }

    public void Initialize(Context context)
    {
        _gameSettings = context.Get<ProjectGameConfig>().GameSettings;

        var levelView = context.Get<LevelView>();
        _swingSounds = levelView.AudioBirdSwing;

        _bird.SetGravity(_gameSettings.BirdGravity);
    }

    public void HandleUserInput()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Jump();
        }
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

    public void DoReset()
    {
        _heightOrigin.position = _spawnPosition;
        _bird.transform.position = _spawnPosition;
        _bird.ShowEyes(true);
        _bird.ResetRotation();
        _bird.HideIndicators();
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
        var randomizedHeightIndex = Random.Range(0, _gameSettings.BirdHeightPoints.Length);
        if (_lastHeightIndex == randomizedHeightIndex)
        {
            randomizedHeightIndex =
                (randomizedHeightIndex + 1) % _gameSettings.BirdHeightPoints.Length;
        }
        _lastHeightIndex = randomizedHeightIndex;

        _nextHeightOrigin = _gameSettings.BirdHeightPoints[randomizedHeightIndex];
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
