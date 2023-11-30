using Game.Domain;
using Game.Enums;
using Game.Managers;
using Game.States;
using Game.UI;
using Injection;
using Project.Config;
using Project.Enums;
using UnityEngine;

namespace Project.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private ProjectStartBehaviour _game;

        [Inject]
        private Context _context;

        [Inject]
        private LevelView _levelView;

        [Inject]
        private GameView _gameView;

        [Inject]
        private AudioManager _audioManager;

        [Inject]
        private HudManager _hudManager;

        [Inject]
        private ParallaxManager _parallaxManager;

        [Inject]
        private DogManager _dogManager;

        [Inject]
        private AirplaneManager _airplaneManager;

        [Inject]
        private SpriteStorage _spriteStorage;

        [Inject]
        private AudioClipStorage _audioStorage;

        private ProjectGameConfig _config;

        public override void Initialize()
        {
            _config = new ProjectGameConfig();
            _config.GameSettings = _game.ConfigAsScriptableObject.GameSettings;

            if (UseSecuredSave())
            {
                GameModel.CurrentSaveEncoderDecoder = new Base64SaveEncoderDecoder();
            }
            var gameModel = GameModel.Load<ProjectGameModel>(_config);

            var inputManager = new InputManager(
                _config.GameSettings.Preferences.MinSensitivity,
                _config.GameSettings.Preferences.MaxSensitivity
            )
            {
                InputType = ConfigureInputType()
            };
            inputManager.SetSensitivity01(gameModel.Sensitivity01);

            var adblockManager = new AdblockManager();
            _spriteStorage.Initialize();
            _audioStorage.Initialize();

            _context.Install(_game.ConfigAsScriptableObject);
            _context.Install(_config);
            _context.Install(gameModel);
            _context.Install(new ScoreManager());
            _context.Install(new PauseManager());
            _context.Install(new PipeManager());
            _context.Install(new SettingsManager());
            _context.Install(inputManager);
            _context.Install(adblockManager);
            _context.Install(new CurrencyManager());
            _context.Install(new SkinManager());
            _context.Install(new LocalizationManager());
            _context.Install(new DailyBonusManager(GetDailyBonusInterval()));

            _hudManager.Orientation = ConfigureHudOrientation();

            SetupScene();

            _parallaxManager.Create(_gameView.Camera);
            _parallaxManager.Layers[0].SetSpeed(_config.GameSettings.Pipe.HorizontalSpeed * -1);

            _dogManager.Hide();

            var birdController = _levelView.BirdController;
            birdController.Initialize(_context);
            birdController.DoReset();

            _context.Install(birdController);

            var advertisementManager = GetAdvertisementManager();
            _context.InstallByType(advertisementManager, typeof(IAdvertisementManager));

            var inAppPurchasingManager = GetInAppPurchasingManager();
            _context.InstallByType(inAppPurchasingManager, typeof(IInAppPurchasingManager));

            _context.ApplyInstall();

            _context.Get<SettingsManager>().ApplyAudio();
            _context.Get<SkinManager>().UnlockDefaultIfNeeded();
            _context
                .Get<LocalizationManager>()
                .CreateFromJson(_game.LocalizationJsonTextAsset.text);
            _context.Get<CurrencyManager>().Setup();
            _context.Get<DailyBonusManager>().Setup();

            _context.Get<SkinManager>().ApplySkin(_levelView.GameplayPreview);

            var nextState = GetNextState();
            _gameStateManager.SwitchToState(nextState);

            advertisementManager.OnInitialized += () =>
            {
                if (adblockManager.ShouldShowBanner())
                {
                    advertisementManager.CreateBannerView();
                }
            };

            advertisementManager.Initialize();

            inAppPurchasingManager.Initialize();

            inAppPurchasingManager.OnInitializedEvent += () =>
            {
                if (
                    inAppPurchasingManager.IsProductAlreadyPurchased(
                        AdblockManager.ADBLOCK_PRODUCT_ID
                    )
                )
                {
                    adblockManager.PurchasedSuccessfully();
                }
            };
        }

        public override void Dispose() { }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new MainMenuState();
            }

            switch (_game.InitialState)
            {
                case StateType.MainMenu:
                    return new MainMenuState();
                case StateType.Gameplay:
                    return new GameplayState();
                case StateType.Tutorial:
                    return new TutorialState();
                default:
                    Debug.LogWarning(
                        $"Initial swith for state [{_game.InitialState}] is not implemened"
                    );
                    return new MainMenuState();
            }
        }

        private HudOrientation ConfigureHudOrientation()
        {
            if (_game.OverrideHudOrientation)
            {
                return _game.HudOrientation;
            }

            if (Application.platform == RuntimePlatform.Android)
            {
                return HudOrientation.Vertical;
            }

            return HudOrientation.Default;
        }

        private InputType ConfigureInputType()
        {
            if (_game.OverrideInputType)
            {
                return _game.InputType;
            }

            if (Application.platform == RuntimePlatform.Android)
            {
                return InputType.PointerDrag;
            }

            return InputType.MousePosition;
        }

        private IAdvertisementManager GetAdvertisementManager()
        {
#if UNITY_ANDROID
            return new AdmobAdvertisementManager();
#else
            return new EmptyAdvertisementManager();
#endif
        }

        private IInAppPurchasingManager GetInAppPurchasingManager()
        {
#if UNITY_ANDROID || UNITY_IOS
            return new UnityInAppPurchasingManager();
#else
            return new EmptyInAppPurchasingManager();
#endif
        }

        private void SetupScene()
        {
            var isVertical = _hudManager.Orientation == HudOrientation.Vertical;

            var gameSettings = _config.GameSettings;
            var platformSettings = isVertical
                ? gameSettings.PlatformVertical
                : gameSettings.PlatformHorizontal;

            _gameView.Camera.fieldOfView = platformSettings.CameraFov;

            _airplaneManager.gameObject.SetActive(isVertical);
        }

        private int GetDailyBonusInterval()
        {
            var props = _config.GameSettings.DailyBonus;
            return Application.isEditor
                ? props.IntervalSecondsEditor
                : props.IntervalSecondsProduction;
        }

        private bool UseSecuredSave()
        {
            var props = _config.GameSettings.Preferences;

            if (Application.isEditor)
            {
                return props.UseSecuredSaveInEditor;
            }

            return props.UseSecuredSave;
        }
    }
}
