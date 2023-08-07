using Game.Domain;
using Game.Enums;
using Game.Managers;
using Game.States;
using Game.UI;
using Injection;
using Project.Config;
using Project.Enums;
using UnityEngine;
using Newtonsoft.Json;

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

        private ProjectGameConfig _config;

        public override void Initialize()
        {
            var config = new ProjectGameConfig();
            if (_game.ConfigAsScriptableObject != null)
            {
                config.GameSettings = _game.ConfigAsScriptableObject.GameSettings;
            }
            else
            {
                config = JsonConvert.DeserializeObject<ProjectGameConfig>(_game.Config.text);
            }

            _config = config;

#if UNITY_WEBGL && !UNITY_EDITOR
            GameModel.CurrentSaveSystem = new WebglSaveSystem();
#endif
            if (config.GameSettings.UseSecuredSave)
            {
                GameModel.CurrentSaveEncoderDecoder = new Base64SaveEncoderDecoder();
            }
            var gameModel = GameModel.Load<ProjectGameModel>(config);

            var inputManager = new InputManager { InputType = ConfigureInputType() };
            var adblockManager = new AdblockManager();
            _game.SpriteStorage.Initialize();

            _context.Install(config);
            _context.Install(gameModel);
            _context.Install(new ScoreManager());
            _context.Install(new PauseManager());
            _context.Install(new PipeManager());
            _context.Install(inputManager);
            _context.Install(adblockManager);
            _context.Install(_game.SpriteStorage);

            _hudManager.Orientation = ConfigureHudOrientation();

            SetupScene();

            var parallaxManager = _levelView.ParallaxManager;
            parallaxManager.Create(_gameView.Camera);
            parallaxManager.Layers[0].SetSpeed(config.GameSettings.PipeHorizontalSpeed * -1);

            var dogManager = _levelView.DogManager;
            dogManager.Hide();

            _context.Install(parallaxManager);
            _context.Install(_levelView.CakeManager);
            _context.Install(dogManager);
            _context.Install(_levelView.AirplaneManager);

            var birdController = _levelView.BirdController;
            birdController.Initialize(_context);
            birdController.DoReset();

            _context.Install(birdController);

            var advertisementManager = GetAdvertisementManager();
            _context.InstallByType(advertisementManager, typeof(IAdvertisementManager));

            var inAppPurchasingManager = GetInAppPurchasingManager();
            _context.InstallByType(inAppPurchasingManager, typeof(IInAppPurchasingManager));

            _context.ApplyInstall();

            _audioManager.SetSfxState(gameModel.IsSfxEnabled);
            _audioManager.SetMusicState(gameModel.IsMusicEnabled);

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

            _levelView.AirplaneManager.gameObject.SetActive(isVertical);
        }
    }
}
