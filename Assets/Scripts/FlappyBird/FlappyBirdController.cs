using Project.Config;
using UnityEngine;

public sealed class FlappyBirdController : MonoBehaviour
{
    [SerializeField]
    private FlappyBirdView _bird;

    [SerializeField]
    private Transform _heightOrigin;

    private ProjectGameConfig _gameConfig;

    private float _nextJumpTime;

    public FlappyBirdView Bird => _bird;

    public void Initialize(ProjectGameConfig config)
    {
        _gameConfig = config;

        _bird.SetGravity(_gameConfig.GameSettings.BirdGravity);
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
        _bird.HandleRotation(_gameConfig.GameSettings.BirdRotationAmount);
    }

    public void HandleAutoJump()
    {
        if (_bird.transform.position.y < _heightOrigin.position.y)
        {
            if (Time.time > _nextJumpTime)
            {
                _nextJumpTime = Time.time + _gameConfig.GameSettings.BirdAutoJumpDelayInSeconds;
                Jump();
            }
        }
    }

    public void DoReset()
    {
        _heightOrigin.position = Vector3.zero;
        _bird.transform.position = Vector3.zero;
    }

    public void SetHeightOrigin(float y)
    {
        var pos = _heightOrigin.position;
        pos.y = y;
        _heightOrigin.position = pos;
    }

    private void Jump()
    {
        _bird.Jump(_gameConfig.GameSettings.BirdJumpHeight);
    }
}
