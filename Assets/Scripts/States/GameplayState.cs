using Game.Core;
using Game.States;
using Injection;
using Project.Config;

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

        private FlappyBirdController _birdController;

        public override void Initialize()
        {
            _birdController = _levelView.BirdController;
            _birdController.Initialize(_gameConfig);

            _timer.FIXED_TICK += Timer_FIXED_TICK;
        }

        public override void Dispose()
        {
            _timer.FIXED_TICK -= Timer_FIXED_TICK;
        }

        private void Timer_FIXED_TICK()
        {
            _birdController.HandleUpdate();
        }
    }
}
