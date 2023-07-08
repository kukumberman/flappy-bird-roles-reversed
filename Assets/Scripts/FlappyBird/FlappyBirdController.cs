using Project.Config;
using UnityEngine;

public sealed class FlappyBirdController : MonoBehaviour
{
    [SerializeField]
    private FlappyBirdView _bird;

    private ProjectGameConfig _gameConfig;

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
        if (_bird.transform.localPosition.y < 0)
        {
            Jump();
        }
    }

    public void DoReset()
    {
        transform.parent.position = Vector3.zero;
        _bird.transform.localPosition = Vector3.zero;
    }

    private void Jump()
    {
        _bird.Jump(_gameConfig.GameSettings.BirdJumpHeight);
    }
}
