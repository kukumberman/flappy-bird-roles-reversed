using System.Collections;
using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using Project.Config;
using UnityEngine;

namespace Project.States
{
    public sealed class TutorialState : GameState
    {
        [Inject]
        private Timer _timer;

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

        private Coroutine _coroutine;

        private int _score;
        private TutorialHudMediator _tutorialHud;

        private bool _isClickAllowed;

        public override void Initialize()
        {
            _isClickAllowed = false;

            _timer.TICK += Timer_TICK;

            _pipeManager.Initialize();

            _birdController.DoReset();

            _birdController.OnCollision += BirdController_OnCollision;
            _birdController.OnLanded += BirdController_OnLanded;

            _tutorialHud = _hudManager.ShowAdditional<TutorialHudMediator>();

            _coroutine = _monoBehaviour.StartCoroutine(MyCoroutine());
        }

        public override void Dispose()
        {
            _tutorialHud = null;
            _hudManager.HideAdditional<TutorialHudMediator>();

            if (_coroutine != null)
            {
                _monoBehaviour.StopCoroutine(_coroutine);
                _coroutine = null;
            }

            _timer.TICK -= Timer_TICK;

            _pipeManager.Dispose();

            _birdController.OnLanded -= BirdController_OnLanded;
            _birdController.OnCollision -= BirdController_OnCollision;
        }

        private void Timer_TICK()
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
                _pipeManager.MoveLastPipeVertically();
            }

            if (_isClickAllowed && Input.GetKeyDown(KeyCode.Mouse0))
            {
                SwitchToGameplay();
            }

#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.Keypad1))
            {
                PipeSetHeight(0);
                BirdSetHeight(0);
            }
            else if (Input.GetKeyDown(KeyCode.Keypad2))
            {
                PipeSetHeight(1);
                BirdSetHeight(1);
            }
            else if (Input.GetKeyDown(KeyCode.Keypad3))
            {
                PipeSetHeight(2);
                BirdSetHeight(2);
            }
#endif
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

        private IEnumerator MyCoroutine()
        {
            var TOP = 0;
            var CENTER = 1;
            var BOTTOM = 2;

            var w = new WaitForSeconds(0.5f);
            var w1 = new WaitForSeconds(1);
            var w2 = new WaitForSeconds(2);

            yield return w1;

            _pipeManager.SpawnPipeOutsideScreen();
            PipeSetHeight(CENTER);

            yield return w;
            _tutorialHud.PlayDown();
            PipeSetHeight(BOTTOM);
            BirdSetHeight(BOTTOM);

            yield return WaitUntilNewScoreIsReached();

            _pipeManager.SpawnPipeOutsideScreen();
            yield return w;
            _tutorialHud.PlayUp();
            PipeSetHeight(CENTER);
            BirdSetHeight(CENTER);

            yield return WaitUntilNewScoreIsReached();

            _pipeManager.SpawnPipeOutsideScreen();
            yield return w;
            _tutorialHud.PlayUp();
            PipeSetHeight(TOP);
            BirdSetHeight(BOTTOM);
        }

        private IEnumerator WaitUntilNewScoreIsReached()
        {
            var currentScore = _score;

            while (true)
            {
                yield return new WaitForSeconds(1);

                if (_score > currentScore)
                {
                    break;
                }
            }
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

                _tutorialHud.GotIt();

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
