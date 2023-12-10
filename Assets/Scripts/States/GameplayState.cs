using Game.Core;
using Game.Managers;
using Game.States;
using Game.UI;
using Game.Utilities;
using Injection;
using Project.Config;
using UnityEngine;

namespace Project.States
{
    public sealed class GameplayState : GameState
    {
        #region Inject
        [Inject]
        private GameView _gameView;

        [Inject]
        private LevelView _levelView;

        [Inject]
        private Timer _timer;

        [Inject]
        private ScoreManager _scoreManager;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private ParallaxManager _parallaxManager;

        [Inject]
        private CakeManager _cakeManager;

        [Inject]
        private FlappyBirdController _birdController;

        [Inject]
        private ProjectGameConfig _gameConfig;

        [Inject]
        private PauseManager _pauseManager;

        [Inject]
        private AudioManager _audioManager;

        [Inject]
        private InputManager _inputManager;

        [Inject]
        private DogManager _dogManager;

        [Inject]
        private AirplaneManager _airplaneManager;

        [Inject]
        private IAdvertisementManager _advertisementManager;

        [Inject]
        private AdblockManager _adblockManager;

        [Inject]
        private PipeManager _pipeManager;

        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private CurrencyManager _currencyManager;

        [Inject]
        private CoinManager _coinManager;
        #endregion

        private TimerDelayer _delayer;

        private int _previousMaxScore;
        private int _attemptCounter;

        private Camera _camera;

        private GameplayHudMediator _gameplayHud;
        private PauseHudMediator _pauseHud;
        private CountdownHudMediator _countdownHud;
        private GameFailureHudMediator _failureHud;

        public override void Initialize()
        {
            _camera = _gameView.Camera;

            _inputManager.Reset();

            _previousMaxScore = _scoreManager.MaxScore;

            _delayer = new TimerDelayer();

            _timer.TICK += Timer_TICK;

            _scoreManager.Score = 0;
            _currencyManager.ResetCollectedCurrency();

            _cakeManager.Initialize();
            _pipeManager.Initialize();
            _pipeManager.SpawnFirstPipe();
            _coinManager.Initialize();

            _birdController.OnCollision += BirdController_OnCollision;
            _birdController.OnLanded += BirdController_OnLanded;
            _birdController.View.SetColliderActive(true);

            _gameplayHud = _hudManager.ShowAdditional<GameplayHudMediator>();
            _gameplayHud.OnPauseClicked += GameplayHud_OnPauseClicked;

            _birdController.DoReset();

            _pauseManager.OnPauseChanged += PauseManager_OnPauseChanged;

            if (!_adblockManager.HasAdblocker)
            {
                _advertisementManager.LoadRewardedAd();
            }

            _audioManager.SetPauseEffect(false);
        }

        public override void Dispose()
        {
            _audioManager.SetPauseEffect(false);

            _gameplayHud.OnPauseClicked -= GameplayHud_OnPauseClicked;
            _gameplayHud = null;

            UnsubscribeFromPauseHud();

            if (_hudManager.IsShowed<PauseHudMediator>())
            {
                _hudManager.HideAdditional<PauseHudMediator>();
            }

            _inputManager.Reset();

            _pauseManager.OnPauseChanged -= PauseManager_OnPauseChanged;

            _cakeManager.Dispose();

            _delayer.Dispose();

            UnsubscribeFromFailureHud();

            if (_hudManager.IsShowed<GameFailureHudMediator>())
            {
                _hudManager.HideAdditional<GameFailureHudMediator>();
            }
            _hudManager.HideAdditional<GameplayHudMediator>();

            _birdController.OnCollision -= BirdController_OnCollision;
            _birdController.OnLanded -= BirdController_OnLanded;

            _timer.TICK -= Timer_TICK;

            _pipeManager.Dispose();
            _coinManager.Dispose();

            _birdController.DoReset();

            _dogManager.Hide();
        }

        private void Timer_TICK()
        {
            _inputManager.DoUpdate();

            if (_inputManager.BackButtonPressedThisFrame() && _birdController.IsAlive)
            {
                if (!_pauseManager.IsPaused)
                {
                    ShowPauseHud();
                }
                else
                {
                    PauseHud_OnContinueClicked();
                }
            }

            if (_pauseManager.IsPaused)
            {
                return;
            }

            _delayer.Tick();

            if (!_birdController.IsGrounded)
            {
                _birdController.HandleRotation();
            }

            if (_birdController.IsAlive)
            {
                _birdController.HandleHeightOrigin();

                _birdController.HandleAutoJump();
                _pipeManager.MovePipes();
                _cakeManager.DoUpdate();

                var mousePosition = _inputManager.GetMousePosition();
                _pipeManager.SetTargetHeightUsingMousePosition(mousePosition);
                _pipeManager.MoveLastPipeVertically();

                _parallaxManager.DoUpdate();
            }
        }

        private void BirdController_OnLanded()
        {
            _birdController.View.RotateSmoothlyToZero(
                _gameConfig.GameSettings.Bird.RotationTweenDuration
            );
            _levelView.AudioBirdGroundHit.PlayRandomSound();
        }

        private void BirdController_OnCollision(
            CollisionObstacleView obstacle,
            CollisionType collisionType
        )
        {
            if (collisionType == CollisionType.Checkpoint)
            {
                _scoreManager.Score += 1;

                _levelView.AudioScore.PlayRandomSound();
            }
            else if (collisionType == CollisionType.Pipe)
            {
                _scoreManager.ApplyMaxScoreIfGreater();
                _birdController.View.ShowEyes(false);
                _birdController.View.DoKnockback(_gameConfig.GameSettings.Bird.KnockbackForce);
                _birdController.View.HideIndicators();

                _levelView.AudioBirdPipeHit.PlayRandomSound();

                var settings = _gameConfig.GameSettings;
                var showDog = settings.DogSpawnChance01 > Random.Range(0, 1f);
                var uiDelay = showDog
                    ? settings.UI.FailureHudDelayInSecondsWithDog
                    : settings.UI.FailureHudDelayInSeconds;

                _delayer.DelayAction(uiDelay, ShowFailureHud);

                if (showDog)
                {
                    ShowDog();
                }

                if (obstacle.AssociatedWith.TryGetComponent<PipeView>(out var pipe))
                {
                    pipe.PlayHitAnimation(_birdController.transform.position.y);
                }

                _gameplayHud.DoWhiteAnimation();
            }
            else if (collisionType == CollisionType.PickableCurrency)
            {
                _levelView.AudioCoin.PlayRandomSound();
                var pickableCurrency = obstacle.GetComponent<PickableCurrencyItemView>();
                var currency = _currencyManager.GetCollectedCurrency(
                    pickableCurrency.Currency.Type
                );
                currency.Amount += pickableCurrency.Currency.Amount;
                _coinManager.RemoveCoin(pickableCurrency);

                CreateFloatingCurrencyPickupText(
                    obstacle.transform.position,
                    pickableCurrency.Currency
                );
            }
        }

        private void CreateFloatingCurrencyPickupText(Vector3 position, CurrencyItem currencyItem)
        {
            var floatingText = Object.Instantiate(
                _levelView.FloatingCurrencyTextPrefab,
                position,
                Quaternion.identity
            );
            floatingText.UpdateVisual(
                currencyItem.Amount,
                CurrencyManager.PrettyCurrencyAsSprite(currencyItem.Type)
            );
            floatingText.AnimateAndForget();
        }

        private void ShowDog()
        {
            var bushes = _parallaxManager.Layers[1];
            var pos = Vector3.zero;

            var count = _pipeManager.Pipes.Count;
            if (count >= 2)
            {
                var p1 = _pipeManager.Pipes[count - 1];
                var p2 = _pipeManager.Pipes[count - 2];
                pos.x = Mathf.Lerp(p1.transform.position.x, p2.transform.position.x, 0.5f);
            }
            else if (count == 1)
            {
                var p1 = _pipeManager.Pipes[0];
                pos.x =
                    p1.transform.position.x + _gameConfig.GameSettings.Pipe.HorizontalGap * 0.5f;
            }
            else
            {
                pos.x = 0;
            }

            pos.y = bushes.GetHeightLevel();
            pos.z = bushes.Bounds.Depth;
            _dogManager.ShowAt(pos);
        }

        private void ShowFailureHud()
        {
            _failureHud = new GameFailureHudMediator(
                _scoreManager.Score,
                _previousMaxScore,
                _scoreManager.Total,
                _attemptCounter == 0
            );

            _failureHud.OnRetryClicked += FailureHud_OnRetryClicked;
            _failureHud.OnMenuClicked += FailureHud_OnMenuClicked;
            _failureHud.OnContinuePlaying += FailureHud_OnContinuePlaying;

            _hudManager.ShowAdditional(_failureHud);

            _currencyManager.TransferCollectedCurrencyToStash();
            _currencyManager.Save();
        }

        private void FailureHud_OnContinuePlaying()
        {
            _hudManager.HideAdditional<GameFailureHudMediator>();

            UnsubscribeFromFailureHud();

            _pauseManager.IsPaused = true;
            _countdownHud = _hudManager.ShowAdditional<CountdownHudMediator>();
            _countdownHud.OnEnd += Failure_CountdownHud_OnEnd;

            _birdController.DoReset();
            _pipeManager.ClearPipes();
            _cakeManager.HandleContinue();
        }

        private void FailureHud_OnMenuClicked()
        {
            _gameStateManager.SwitchToState(new MainMenuState());
        }

        private void FailureHud_OnRetryClicked()
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }

        private void ShowPauseHud()
        {
            _audioManager.SetPauseEffect(true);
            _pauseManager.IsPaused = true;
            _pauseHud = _hudManager.ShowAdditional<PauseHudMediator>();
            _pauseHud.OnContinueClicked += PauseHud_OnContinueClicked;
            _pauseHud.OnMenuClicked += PauseHud_OnMenuClicked;
        }

        private void GameplayHud_OnPauseClicked()
        {
            ShowPauseHud();
        }

        private void PauseHud_OnMenuClicked()
        {
            _pauseManager.IsPaused = false;
            _gameStateManager.SwitchToState(new MainMenuState());
        }

        private void PauseHud_OnContinueClicked()
        {
            UnsubscribeFromPauseHud();
            _hudManager.HideAdditional<PauseHudMediator>();

            if (_countdownHud != null)
            {
                return;
            }

            _countdownHud = _hudManager.ShowAdditional<CountdownHudMediator>();
            _countdownHud.OnEnd += Pause_CountdownHud_OnEnd;

            _audioManager.SetPauseEffect(false);
        }

        private void Pause_CountdownHud_OnEnd()
        {
            _countdownHud.OnEnd -= Pause_CountdownHud_OnEnd;
            _countdownHud = null;
            _hudManager.HideAdditional<CountdownHudMediator>();
            _pauseManager.IsPaused = false;
        }

        private void Failure_CountdownHud_OnEnd()
        {
            _countdownHud.OnEnd -= Failure_CountdownHud_OnEnd;
            _countdownHud = null;
            _hudManager.HideAdditional<CountdownHudMediator>();
            _pauseManager.IsPaused = false;
            ContinuePlaying();
        }

        private void PauseManager_OnPauseChanged()
        {
            _birdController.View.OnPauseChanged(_pauseManager.IsPaused);
            _airplaneManager.OnPauseChanged(_pauseManager.IsPaused);

            if (!_pauseManager.IsPaused)
            {
                var pipe = _pipeManager.Pipes[_pipeManager.Pipes.Count - 1];
                var screenY = _camera.WorldToScreenPoint(Vector3.up * pipe.transform.position.y).y;
                _inputManager.OverridePosition(Vector3.up * screenY);
            }
        }

        private void ContinuePlaying()
        {
            _attemptCounter += 1;
            _dogManager.Hide();
        }

        private void UnsubscribeFromPauseHud()
        {
            if (_pauseHud != null)
            {
                _pauseHud.OnContinueClicked -= PauseHud_OnContinueClicked;
                _pauseHud.OnMenuClicked -= PauseHud_OnMenuClicked;
                _pauseHud = null;
            }
        }

        private void UnsubscribeFromFailureHud()
        {
            if (_failureHud != null)
            {
                _failureHud.OnRetryClicked -= FailureHud_OnRetryClicked;
                _failureHud.OnMenuClicked -= FailureHud_OnMenuClicked;
                _failureHud.OnContinuePlaying -= FailureHud_OnContinuePlaying;
                _failureHud = null;
            }
        }
    }
}
