using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using Project.Config;
using UnityEngine;

namespace Project.States
{
    public sealed class GameplayState : GameState
    {
        [Inject]
        private LevelView _levelView;

        [Inject]
        private Timer _timer;

        [Inject]
        private ProjectGameConfig _gameConfig;

        [Inject]
        private ScoreManager _scoreManager;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private Context _context;

        private FlappyBirdController _birdController;
        private PipeManager _pipeManager;

        private bool _isAlive = true;

        private float _nextTimeToChangeHeightOrigin;
        private int _lastHeightIndex;

        public override void Initialize()
        {
            _pipeManager = new PipeManager();
            _context.Install(_pipeManager);
            _context.ApplyInstall();

            _birdController = _levelView.BirdController;
            _birdController.Initialize(_gameConfig);
            _birdController.DoReset();

            _timer.TICK += Timer_TICK;

            _pipeManager.Initialize();

            _birdController.Bird.OnCollision += Bird_OnCollision;

            _scoreManager.Score = 0;

            _hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            if (_hudManager.IsShowed<GameFailureHudMediator>())
            {
                _hudManager.HideAdditional<GameFailureHudMediator>();
            }
            _hudManager.HideAdditional<GameplayHudMediator>();

            _birdController.Bird.OnCollision -= Bird_OnCollision;

            _timer.TICK -= Timer_TICK;

            _pipeManager.Dispose();
        }

        private void Timer_TICK()
        {
            _birdController.HandleRotation();

            if (_isAlive)
            {
                HandleHeightOrigin();

                _birdController.HandleAutoJump();
                _pipeManager.MovePipes();

                HandleMouseInput();
            }
        }

        private void HandleMouseInput()
        {
            _pipeManager.MoveLastPipeVertically();

            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                _pipeManager.HandleClick();
            }
        }

        private void HandleHeightOrigin()
        {
            if (Time.time > _nextTimeToChangeHeightOrigin)
            {
                var settings = _gameConfig.GameSettings;
                _nextTimeToChangeHeightOrigin = Time.time + settings.BirdChangeHeightTimeDelay;

                var randomizedHeightIndex = Random.Range(0, settings.BirdHeightPoints.Length);
                if (_lastHeightIndex == randomizedHeightIndex)
                {
                    randomizedHeightIndex =
                        (randomizedHeightIndex + 1) % settings.BirdHeightPoints.Length;
                }
                _lastHeightIndex = randomizedHeightIndex;

                var y = settings.BirdHeightPoints[randomizedHeightIndex];
                _birdController.SetHeightOrigin(y);
            }
        }

        private void Bird_OnCollision(CollisionType collisionType)
        {
            if (!_isAlive)
            {
                return;
            }

            if (collisionType == CollisionType.Checkpoint)
            {
                _scoreManager.Score += 1;
            }
            else if (collisionType == CollisionType.Pipe || collisionType == CollisionType.Ground)
            {
                _isAlive = false;
                _scoreManager.ApplyMaxScoreIfGreater();
                _hudManager.ShowAdditional<GameFailureHudMediator>();
            }
        }
    }
}
