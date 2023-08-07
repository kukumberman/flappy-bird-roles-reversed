using Game.Core;
using Game.Managers;
using Game.States;
using Injection;

namespace Project.States
{
    public sealed class MainMenuState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private Timer _timer;

        [Inject]
        private FlappyBirdController _birdController;

        [Inject]
        private ParallaxManager _parallaxManager;

        [Inject]
        private InputManager _inputManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MenuHudMediator>();

            _timer.TICK += Timer_TICK;
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MenuHudMediator>();

            _timer.TICK -= Timer_TICK;
        }

        private void Timer_TICK()
        {
            _birdController.HandleAutoJump();

            _parallaxManager.DoUpdate();

            if (_hudManager.Orientation != Game.Enums.HudOrientation.Vertical)
            {
                _inputManager.DetectInput();
            }
        }
    }
}
