using System;
using System.Collections;
using Game.Core;
using Game.Managers;
using Game.States;
using Game.UI;
using Injection;
using Project.Config;
using UnityEngine;

namespace Project.States
{
    public sealed class TutorialState : GameState
    {
        private const int TOP = 0;
        private const int CENTER = 1;
        private const int BOTTOM = 2;

        [Inject]
        private Timer _timer;

        [Inject]
        private GameView _gameView;

        [Inject]
        private ParallaxManager _parallaxManager;

        [Inject]
        private PipeManager _pipeManager;

        [Inject]
        private ProjectGameConfig _gameConfig;

        [Inject]
        private FlappyBirdController _birdController;

        [Inject]
        private LevelView _levelView;

        [Inject]
        private EmptyMonoBehaviourScript _monoBehaviour;

        [Inject]
        private ProjectGameModel _gameModel;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private PauseManager _pauseManager;

        [Inject]
        private AirplaneManager _airplaneManager;

        [Inject]
        private InputManager _inputManager;

        private Camera _camera;

        private Coroutine _coroutine;

        private int _score;
        private TutorialHudMediator _tutorialHud;

        private bool _isClickAllowed;

        private bool _isPipeInputAllowed;

        public override void Initialize()
        {
            _inputManager.Reset();

            _isClickAllowed = false;

            _camera = _gameView.Camera;

            _timer.TICK += Timer_TICK;

            _pipeManager.Initialize();

            _birdController.DoReset();

            _birdController.OnCollision += BirdController_OnCollision;
            _birdController.OnLanded += BirdController_OnLanded;

            _pauseManager.OnPauseChanged += PauseManager_OnPauseChanged;

            _tutorialHud = _hudManager.ShowAdditional<TutorialHudMediator>();

            _coroutine = _monoBehaviour.StartCoroutine(TutorialCoroutine());
        }

        public override void Dispose()
        {
            _inputManager.Reset();

            _tutorialHud = null;
            _hudManager.HideAdditional<TutorialHudMediator>();

            if (_coroutine != null)
            {
                _monoBehaviour.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            _timer.TICK -= Timer_TICK;

            _pipeManager.Dispose();

            _pauseManager.OnPauseChanged -= PauseManager_OnPauseChanged;

            _birdController.OnLanded -= BirdController_OnLanded;
            _birdController.OnCollision -= BirdController_OnCollision;
        }

        private void Timer_TICK()
        {
            if (!_pauseManager.IsPaused)
            {
                HandleBirdUpdate();

                _pipeManager.MoveLastPipeVertically();
            }

            if (_isPipeInputAllowed)
            {
                _inputManager.DoUpdate();
                var mousePosition = _inputManager.GetMousePosition();
                _pipeManager.SetTargetHeightUsingMousePosition(mousePosition);
                _pipeManager.MoveLastPipeVertically();
            }

            if (_isClickAllowed && Input.GetKeyDown(KeyCode.Mouse0))
            {
                SwitchToGameplay();
            }
        }

        private void PauseManager_OnPauseChanged()
        {
            _birdController.OnPauseChanged(_pauseManager.IsPaused);
            _airplaneManager.OnPauseChanged(_pauseManager.IsPaused);
        }

        private void HandleBirdUpdate()
        {
            if (!_birdController.IsGrounded)
            {
                _birdController.HandleRotation();
            }

            if (_birdController.IsAlive)
            {
                _birdController.HandleTimer1();
                _birdController.HandleAutoJump();

                _parallaxManager.DoUpdate();
                _pipeManager.MovePipes(false);
            }
        }

        private void PipeSetHeight(int heightIndex)
        {
            var y = _gameConfig.GameSettings.BirdHeightPoints[heightIndex];
            _pipeManager.SetTargetHeight(y);
        }

        private void BirdSetHeight(int heightIndex)
        {
            var y = _gameConfig.GameSettings.BirdHeightPoints[heightIndex];
            _birdController.SetHextHeightOrigin(y);
        }

        private IEnumerator TutorialCoroutine()
        {
            _tutorialHud.Hud.SetFingerActive(false);
            _tutorialHud.Hud.SetPopupActive(false);
            _tutorialHud.Hud.SetMaskActive(false);

            yield return new WaitForSeconds(1);
            yield return Tutorial_ShowBirdInfo();

            yield return new WaitForSeconds(1);
            yield return Tutorial_ShowIndicatorInfo();

            yield return new WaitForSeconds(1);
            yield return Tutorial_ShowPipeInfo();

            yield return new WaitForSeconds(2);
            yield return Tutorial_ShowCompleted();

            yield return new WaitForSeconds(1);
            yield return Tutorial_End();
        }

        private IEnumerator WaitUntil_BirdIsNearPipe()
        {
            var distanceThreshold = _gameConfig.GameSettings.PipeHorizontalGap;

            var pipe = _pipeManager.Pipes[_pipeManager.Pipes.Count - 1];

            var wait = new WaitForSeconds(1f / 10);

            while (true)
            {
                yield return wait;

                var distance = pipe.transform.position.x - _birdController.transform.position.x;

                if (distance < distanceThreshold)
                {
                    break;
                }
            }
        }

        private IEnumerator WaitWhile_IsPaused()
        {
            if (!_pauseManager.IsPaused)
            {
                yield break;
            }

            var wait = new WaitForSeconds(1f / 10);

            while (true)
            {
                if (_pauseManager.IsPaused)
                {
                    yield return wait;
                }
                else
                {
                    yield break;
                }
            }
        }

        private IEnumerator WaitUntil_VerticalHeightAligned(Action<int> action)
        {
            var pipe = _pipeManager.Pipes[_pipeManager.Pipes.Count - 1];

            var wait = new WaitForSeconds(1f / 10);

            _isPipeInputAllowed = true;

            int direction = 0;

            while (true)
            {
                yield return wait;

                var y1 = pipe.transform.position.y;
                var y2 = _birdController.transform.position.y;

                var distance = Mathf.Abs(y1 - y2);

                var sign = Math.Sign(y2 - y1);
                if (direction != sign)
                {
                    direction = sign;
                    action?.Invoke(sign);
                }

                //var moveUp = y1 < y2;
                //if (moveUp) { }
                //else { }

                if (distance < 0.2f)
                {
                    break;
                }
            }

            _isPipeInputAllowed = false;
        }

        private IEnumerator WaitUntil_UserPressContinue()
        {
            var pressed = false;
            Action action = () => pressed = true;

            _tutorialHud.Hud.OnContinueClicked += action;

            var wait = new WaitForSeconds(1f / 10);

            while (true)
            {
                if (pressed)
                {
                    break;
                }

                yield return wait;
            }

            _tutorialHud.Hud.OnContinueClicked -= action;
        }

        private IEnumerator Tutorial_ShowBirdInfo()
        {
            _pauseManager.IsPaused = true;
            _tutorialHud.Hud.SetPopupActive(true);
            _tutorialHud.Hud.SetPopupText("bird");
            _tutorialHud.Hud.SetMaskActive(true);
            _tutorialHud.Hud.SetMaskPosition(
                _camera.WorldToScreenPoint(_birdController.transform.position)
            );
            _pauseManager.IsPaused = true;
            yield return WaitUntil_UserPressContinue();
            _pauseManager.IsPaused = false;
            _tutorialHud.Hud.SetPopupActive(false);
            _tutorialHud.Hud.SetMaskActive(false);
        }

        private IEnumerator Tutorial_ShowIndicatorInfo()
        {
            BirdSetHeight(BOTTOM);

            _pauseManager.IsPaused = true;
            _tutorialHud.Hud.SetPopupActive(true);
            _tutorialHud.Hud.SetPopupText("indicator");
            _tutorialHud.Hud.SetMaskActive(true);
            _tutorialHud.Hud.SetMaskPosition(
                _camera.WorldToScreenPoint(_birdController.transform.position - Vector3.up * 1)
            );
            _pauseManager.IsPaused = true;
            yield return WaitUntil_UserPressContinue();
            _pauseManager.IsPaused = false;
            _tutorialHud.Hud.SetPopupActive(false);
            _tutorialHud.Hud.SetMaskActive(false);
        }

        private IEnumerator Tutorial_ShowPipeInfo()
        {
            Action<int> action = (direction) =>
            {
                _tutorialHud.Hud.PlayInDirection(direction);
            };

            _pipeManager.SpawnPipeOutsideScreen();
            PipeSetHeight(CENTER);

            yield return WaitUntil_BirdIsNearPipe();
            _pauseManager.IsPaused = true;

            _tutorialHud.Hud.SetPopupActive(true);
            _tutorialHud.Hud.SetPopupText("pipe");
            yield return WaitUntil_UserPressContinue();
            _tutorialHud.Hud.SetPopupActive(false);

            _tutorialHud.Hud.SetFingerActive(true);
            yield return WaitUntil_VerticalHeightAligned(action);
            _tutorialHud.Hud.SetFingerActive(false);
            _pauseManager.IsPaused = false;
        }

        private IEnumerator Tutorial_ShowCompleted()
        {
            _pauseManager.IsPaused = true;

            _tutorialHud.Hud.SetPopupActive(true);
            _tutorialHud.Hud.SetPopupText("completed");

            yield return WaitUntil_UserPressContinue();
            _tutorialHud.Hud.SetPopupActive(false);

            _pauseManager.IsPaused = false;
        }

        private IEnumerator Tutorial_End()
        {
            BirdSetHeight(CENTER);
            yield return new WaitForSeconds(2);
            SwitchToGameplay();
        }

        private void BirdController_OnLanded()
        {
            _birdController.View.RotateSmoothlyToZero(
                _gameConfig.GameSettings.BirdRotationTweenDuration
            );
            _levelView.AudioBirdGroundHit.PlayRandomSound();
        }

        private void BirdController_OnCollision(CollisionType collisionType)
        {
            if (collisionType == CollisionType.Checkpoint)
            {
                _score += 1;
            }

            if (collisionType == CollisionType.Pipe)
            {
                _birdController.View.ShowEyes(false);
                _birdController.View.DoKnockback(_gameConfig.GameSettings.BirdKnockbackForce);

                _levelView.AudioBirdPipeHit.PlayRandomSound();

                _isClickAllowed = true;
            }
        }

        private void SwitchToGameplay()
        {
            _gameModel.SkipTutorial = true;
            _gameModel.TutorialCompleted = true;
            _gameModel.Save();
            _gameStateManager.SwitchToState(new GameplayState());
        }
    }
}
