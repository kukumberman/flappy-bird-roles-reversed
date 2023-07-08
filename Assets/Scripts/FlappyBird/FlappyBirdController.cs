using Injection;
using Project.Config;
using UnityEngine;

public sealed class FlappyBirdController : MonoBehaviour
{
    [SerializeField]
    private FlappyBirdView _bird;

    private ProjectGameConfig _gameConfig;

    public void Initialize(ProjectGameConfig config)
    {
        _gameConfig = config;

        _bird.SetGravity(_gameConfig.BirdSettings.BirdGravity);
    }

    public void HandleUpdate()
    {
        _bird.HandleRotation(_gameConfig.BirdSettings.BirdRotationAmount);

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            _bird.Jump(_gameConfig.BirdSettings.BirdJumpHeight);
        }
    }
}
