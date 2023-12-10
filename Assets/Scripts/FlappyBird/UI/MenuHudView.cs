using System;
using Core;
using Game.Core;
using Game.Core.UI;
using Game.Enums;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project;
using Project.States;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class MenuHudModel : Observable
{
    public sealed class Localization
    {
        public string MaxScore;
        public string Play;
        public string Skins;
        public string Settings;
        public string SupportUs;
        public string SkipTutorial;
    }

    public CurrencyWallet Wallet;
    public int MaxScore;
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public bool SupporterPackVisible;
    public bool PremiumStoreVisible;
    public bool TutorialToggleVisible;
    public bool TutorialToggleChecked;
    public Sprite LogoSprite;
    public bool IsDailyBonusAvailable;
    public bool IsFreeRewardAvailable;
    public Localization I18N;
}

public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
{
    private int kDebugTouchCount = 3;

    public event Action OnPlayButtonClicked;
    public event Action OnSkinShopButtonClicked;
    public event Action OnSettingsButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;
    public event Action OnSupportButtonClicked;
    public event Action OnCreditsButtonClicked;
    public event Action OnDailyBonusButtonClicked;
    public event Action OnPremiumStoreButtonClicked;
    public event Action<bool> OnToggleValueChanged;
    public event Action DebugOnTutorialSkipRequested;

    #region SerializeField
    [SerializeField]
    private Image _imgLogo;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnPlay;

    [SerializeField]
    private Button _btnSkinShop;

    [SerializeField]
    private Button _btnSettings;

    [SerializeField]
    private Button _btnSupport;

    [SerializeField]
    private Button _btnCredits;

    [SerializeField]
    private Button _btnDailyBonus;

    [SerializeField]
    private Button _btnPremiumStore;

    [SerializeField]
    private GameObject _contentDailyBonusNotification;

    [SerializeField]
    private GameObject _contentFreeRewardNotification;

    [SerializeField]
    private Toggle _tutorialToggle;

    [SerializeField]
    private SoundButtonsView _soundButtonsView;

    [SerializeField]
    private CurrencyCollectionView _currencyCollectionView;

    [Tooltip("Elements that should disabled when credits window is active")]
    [SerializeField]
    private GameObject[] _allVisible;

    [Tooltip("Elements that should be disabled when tutorial is not completed")]
    [SerializeField]
    private GameObject[] _contentsFirstTimeEnter;

    [Header("Localization")]
    [SerializeField]
    private Text _txtMaxScoreTitle;

    [SerializeField]
    private Text _txtPlay;

    [SerializeField]
    private Text _txtSkins;

    [SerializeField]
    private Text _txtSettings;

    [SerializeField]
    private Text _txtSupportUs;

    [SerializeField]
    private Text _txtSkipTutorial;
    #endregion

    protected override void OnEnable()
    {
        _btnPlay.onClick.AddListener(ButtonPlayClickHandler);
        _btnSkinShop.onClick.AddListener(ButtonSkinShopClickHandler);
        _btnSettings.onClick.AddListener(ButtonSettingsClickHandler);
        _btnCredits.onClick.AddListener(ButtonCreditsClickHandler);
        _btnDailyBonus.onClick.AddListener(ButtonDailyBonusClickHandler);
        _btnPremiumStore.onClick.AddListener(ButtonPremiumStoreClickHandler);
        _tutorialToggle.onValueChanged.AddListener(ToggleTutorialValueChanged);
        _soundButtonsView.OnSfxButtonClicked += ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked += ButtonMusicClickHandler;

        if (_btnSupport != null)
        {
            _btnSupport.onClick.AddListener(ButtonSupportClickHandler);
        }
    }

    protected override void OnDisable()
    {
        _btnPlay.onClick.RemoveListener(ButtonPlayClickHandler);
        _btnSkinShop.onClick.RemoveListener(ButtonSkinShopClickHandler);
        _btnSettings.onClick.RemoveListener(ButtonSettingsClickHandler);
        _btnCredits.onClick.RemoveListener(ButtonCreditsClickHandler);
        _btnDailyBonus.onClick.RemoveListener(ButtonDailyBonusClickHandler);
        _btnPremiumStore.onClick.RemoveListener(ButtonPremiumStoreClickHandler);
        _tutorialToggle.onValueChanged.RemoveListener(ToggleTutorialValueChanged);
        _soundButtonsView.OnSfxButtonClicked -= ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked -= ButtonMusicClickHandler;

        if (_btnSupport != null)
        {
            _btnSupport.onClick.RemoveListener(ButtonSupportClickHandler);
        }
    }

    private void Update()
    {
        HandleDebugInput();
    }

    protected override void OnApplyModel(MenuHudModel model)
    {
        _currencyCollectionView.Setup(model.Wallet);

        Update1stTimeVisibility();
    }

    protected override void OnModelChanged(MenuHudModel model)
    {
        _txtMaxScore.text = $"{model.MaxScore}";
        _soundButtonsView.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);
        _tutorialToggle.SetIsOnWithoutNotify(model.TutorialToggleChecked);

        if (_btnSupport != null)
        {
            _btnSupport.gameObject.SetActive(model.SupporterPackVisible);
        }

        _btnPremiumStore.gameObject.SetActive(model.PremiumStoreVisible);

        _imgLogo.sprite = model.LogoSprite;

        _contentDailyBonusNotification.SetActive(model.IsDailyBonusAvailable);
        _contentFreeRewardNotification.SetActive(model.IsFreeRewardAvailable);

        UpdateLocalizedText();

        Update1stTimeVisibility();
    }

    public void SetVisible(bool active)
    {
        foreach (var item in _allVisible)
        {
            item.SetActive(active);
        }
    }

    #region ClickHandler
    private void ButtonPlayClickHandler()
    {
        OnPlayButtonClicked.SafeInvoke();
    }

    private void ButtonSkinShopClickHandler()
    {
        OnSkinShopButtonClicked.SafeInvoke();
    }

    private void ButtonSettingsClickHandler()
    {
        OnSettingsButtonClicked.SafeInvoke();
    }

    private void ButtonSfxClickHandler()
    {
        OnSfxButtonClicked.SafeInvoke();
    }

    private void ButtonMusicClickHandler()
    {
        OnMusicButtonClicked.SafeInvoke();
    }

    private void ButtonSupportClickHandler()
    {
        OnSupportButtonClicked.SafeInvoke();
    }

    private void ButtonCreditsClickHandler()
    {
        OnCreditsButtonClicked.SafeInvoke();
    }

    private void ButtonDailyBonusClickHandler()
    {
        OnDailyBonusButtonClicked.SafeInvoke();
    }

    private void ButtonPremiumStoreClickHandler()
    {
        OnPremiumStoreButtonClicked.SafeInvoke();
    }
    #endregion

    private void ToggleTutorialValueChanged(bool isOn)
    {
        OnToggleValueChanged.SafeInvoke(isOn);
    }

    private void UpdateLocalizedText()
    {
        _txtMaxScoreTitle.text = Model.I18N.MaxScore;
        _txtPlay.text = Model.I18N.Play;
        _txtSkins.text = Model.I18N.Skins;
        _txtSettings.text = Model.I18N.Settings;
        _txtSupportUs.text = Model.I18N.SupportUs;
        _txtSkipTutorial.text = Model.I18N.SkipTutorial;
    }

    private void Update1stTimeVisibility()
    {
        for (int i = 0; i < _contentsFirstTimeEnter.Length; i++)
        {
            _contentsFirstTimeEnter[i].SetActive(Model.TutorialToggleVisible);
        }
    }

    private void HandleDebugInput()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            var mousePosition = Input.mousePosition;
            var localMousePosition = _imgLogo.rectTransform.InverseTransformPoint(mousePosition);
            if (_imgLogo.rectTransform.rect.Contains(localMousePosition))
            {
                DebugOnTutorialSkipRequested.SafeInvoke();
            }
        }

        if (Input.touchCount == kDebugTouchCount)
        {
            var contains = true;

            for (int i = 0; i < Input.touchCount; i++)
            {
                var mousePosition = Input.GetTouch(i).position;
                var localMousePosition = _imgLogo.rectTransform.InverseTransformPoint(
                    mousePosition
                );
                if (!_imgLogo.rectTransform.rect.Contains(localMousePosition))
                {
                    contains = false;
                    break;
                }
            }

            if (contains)
            {
                DebugOnTutorialSkipRequested.SafeInvoke();
            }
        }
    }
}

public sealed class MenuHudMediator : Mediator<MenuHudView>
{
    [Inject]
    private ScoreManager _scoreManager;

    [Inject]
    private GameStateManager _gameStateManager;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private SettingsManager _settingsManager;

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private AdblockManager _adblockManager;

    [Inject]
    private SpriteStorage _spriteStorage;

    [Inject]
    private LocalizationManager _localizationManager;

    [Inject]
    private IInAppPurchasingManager _inAppPurchasingManager;

    [Inject]
    private CurrencyManager _currencyManager;

    [Inject]
    private DailyBonusManager _dailyBonusManager;

    [Inject]
    private Timer _timer;

    private MenuHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
        _view.OnSkinShopButtonClicked += View_OnSkinShopButtonClicked;
        _view.OnSettingsButtonClicked += View_OnSettingsButtonClicked;
        _view.OnSfxButtonClicked += View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked += View_OnMusicButtonClicked;
        _view.OnToggleValueChanged += View_OnToggleValueChanged;
        _view.OnSupportButtonClicked += View_OnSupportButtonClicked;
        _view.OnCreditsButtonClicked += View_OnCreditsButtonClicked;
        _view.OnDailyBonusButtonClicked += View_OnDailyBonusButtonClicked;
        _view.OnPremiumStoreButtonClicked += View_OnPremiumStoreButtonClicked;
        _view.DebugOnTutorialSkipRequested += View_DebugOnTutorialSkipRequested;

        _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;
        _adblockManager.OnChanged += AdblockManager_OnChanged;
        _inAppPurchasingManager.OnInitializedEvent += InAppPurchasingManager_OnInitializedEvent;

        _settingsManager.OnSfxStateChanged += SettingsManager_OnSfxStateChanged;
        _settingsManager.OnMusicStateChanged += SettingsManager_OnMusicStateChanged;

        _localizationManager.OnLanguageChanged += LocalizationManager_OnLanguageChanged;

        _dailyBonusManager.OnRewardClaimed += DailyBonusManager_OnRewardClaimed;
        _dailyBonusManager.OnIntervalTick += DailyBonusManager_OnIntervalTick;

        _viewModel = new MenuHudModel
        {
            Wallet = _currencyManager.MainWallet,
            MaxScore = _scoreManager.MaxScore,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
            IsMusicEnabled = _gameModel.IsMusicEnabled,
            SupporterPackVisible = IsSupportVisible(),
            PremiumStoreVisible = _inAppPurchasingManager.IsInitialized,
            TutorialToggleVisible = IsTutorialToggleVisible(),
            TutorialToggleChecked = _gameModel.SkipTutorial,
            LogoSprite = GetLogoSprite(),
            IsDailyBonusAvailable = !_dailyBonusManager.IsTodayRewardClaimed(),
            IsFreeRewardAvailable = _dailyBonusManager.IsFreeRewardAvailable(),
            I18N = new MenuHudModel.Localization(),
        };

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
        _view.OnSkinShopButtonClicked -= View_OnSkinShopButtonClicked;
        _view.OnSettingsButtonClicked -= View_OnSettingsButtonClicked;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;
        _view.OnToggleValueChanged -= View_OnToggleValueChanged;
        _view.OnSupportButtonClicked -= View_OnSupportButtonClicked;
        _view.OnCreditsButtonClicked -= View_OnCreditsButtonClicked;
        _view.OnDailyBonusButtonClicked -= View_OnDailyBonusButtonClicked;
        _view.OnPremiumStoreButtonClicked -= View_OnPremiumStoreButtonClicked;
        _view.DebugOnTutorialSkipRequested -= View_DebugOnTutorialSkipRequested;

        _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;
        _adblockManager.OnChanged -= AdblockManager_OnChanged;
        _inAppPurchasingManager.OnInitializedEvent -= InAppPurchasingManager_OnInitializedEvent;

        _settingsManager.OnSfxStateChanged -= SettingsManager_OnSfxStateChanged;
        _settingsManager.OnMusicStateChanged -= SettingsManager_OnMusicStateChanged;

        _localizationManager.OnLanguageChanged -= LocalizationManager_OnLanguageChanged;

        _dailyBonusManager.OnRewardClaimed -= DailyBonusManager_OnRewardClaimed;
        _dailyBonusManager.OnIntervalTick -= DailyBonusManager_OnIntervalTick;
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.MaxScore = _localizationManager.GetValue("menu_max_score");
        _viewModel.I18N.Play = _localizationManager.GetValue("menu_play");
        _viewModel.I18N.Skins = _localizationManager.GetValue("menu_skins");
        _viewModel.I18N.Settings = _localizationManager.GetValue("menu_settings");
        _viewModel.I18N.SupportUs = _localizationManager.GetValue("menu_support");
        _viewModel.I18N.SkipTutorial = _localizationManager.GetValue("menu_skip_tutorial");
    }

    private void AdblockManager_OnChanged()
    {
        _viewModel.SupporterPackVisible = IsSupportVisible();
        _viewModel.SetChanged();
    }

    private void InAppPurchasingManager_OnInitializedEvent()
    {
        _viewModel.SupporterPackVisible = IsSupportVisible();
        _viewModel.PremiumStoreVisible = true;
        _viewModel.SetChanged();
    }

    private void LocalizationManager_OnLanguageChanged()
    {
        PopulateLocalizedText();

        _viewModel.SetChanged();
    }

    private void DailyBonusManager_OnRewardClaimed()
    {
        _viewModel.IsDailyBonusAvailable = false;
        _viewModel.SetChanged();
    }

    private void DailyBonusManager_OnIntervalTick()
    {
        var available = !_dailyBonusManager.IsTodayRewardClaimed();
        if (available != _viewModel.IsDailyBonusAvailable)
        {
            _viewModel.IsDailyBonusAvailable = available;
            _viewModel.SetChanged();
        }
    }

    private void Timer_ONE_SECOND_TICK()
    {
        var status = _dailyBonusManager.IsFreeRewardAvailable();
        if (_viewModel.IsFreeRewardAvailable != status)
        {
            _viewModel.IsFreeRewardAvailable = status;
            _viewModel.SetChanged();
        }
    }

    private bool IsTutorialToggleVisible()
    {
        if (_hudManager.Orientation == HudOrientation.Vertical)
        {
            if (_gameModel.TutorialCompleted)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsSupportVisible()
    {
        if (!_inAppPurchasingManager.IsInitialized)
        {
            return false;
        }

        return _adblockManager.ShouldShowBanner();
    }

    private Sprite GetLogoSprite()
    {
        var key = _hudManager.Orientation == HudOrientation.Vertical ? "logo_mobile" : "logo";
        return _spriteStorage.Get(key);
    }

    private void View_OnPlayButtonClicked()
    {
        if (!_gameModel.TutorialCompleted)
        {
            _gameStateManager.SwitchToState(new TutorialState());

            return;
        }

        if (_gameModel.SkipTutorial || _hudManager.Orientation != HudOrientation.Vertical)
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }
        else
        {
            _gameStateManager.SwitchToState(new TutorialState());
        }
    }

    private void View_OnSkinShopButtonClicked()
    {
        var hud = _hudManager.ShowAdditional<SkinShopHudMediator>();
        hud.OnClose += () => _hudManager.HideAdditional<SkinShopHudMediator>();
    }

    private void View_OnSettingsButtonClicked()
    {
        var settingsHud = _hudManager.ShowAdditional<SettingsHudMediator>();
        settingsHud.OnClose += () => _hudManager.HideAdditional<SettingsHudMediator>();
    }

    private void View_OnSfxButtonClicked()
    {
        _settingsManager.IsSfxEnabled = !_settingsManager.IsSfxEnabled;
        _settingsManager.Save();
        _viewModel.IsSfxEnabled = _settingsManager.IsSfxEnabled;
        _viewModel.SetChanged();
    }

    private void View_OnMusicButtonClicked()
    {
        _settingsManager.IsMusicEnabled = !_settingsManager.IsMusicEnabled;
        _settingsManager.Save();
        _viewModel.IsMusicEnabled = _settingsManager.IsMusicEnabled;
        _viewModel.SetChanged();
    }

    private void SettingsManager_OnSfxStateChanged()
    {
        _viewModel.IsSfxEnabled = _settingsManager.IsSfxEnabled;
        _viewModel.SetChanged();
    }

    private void SettingsManager_OnMusicStateChanged()
    {
        _viewModel.IsMusicEnabled = _settingsManager.IsMusicEnabled;
        _viewModel.SetChanged();
    }

    private void View_OnToggleValueChanged(bool isOn)
    {
        _viewModel.TutorialToggleChecked = isOn;
        _viewModel.SetChanged();

        _gameModel.SkipTutorial = isOn;
        _gameModel.Save();
    }

    private void View_OnSupportButtonClicked()
    {
        _hudManager.ShowAdditional<SupportUsHudMediator>();
    }

    private void View_OnCreditsButtonClicked()
    {
        _view.SetVisible(false);
        var hud = _hudManager.ShowAdditional<CreditsHudMediator>();
        hud.OnClose += () =>
        {
            _view.SetVisible(true);
            _hudManager.HideAdditional<CreditsHudMediator>();
        };
    }

    private void View_OnDailyBonusButtonClicked()
    {
        var hud = _hudManager.ShowAdditional<DailyBonusHudMediator>();
        hud.OnClose += () =>
        {
            _hudManager.HideAdditional<DailyBonusHudMediator>();
        };
    }

    private void View_OnPremiumStoreButtonClicked()
    {
        var hud = _hudManager.ShowAdditional<PremiumStoreHudMediator>();
        hud.OnClose += () =>
        {
            _hudManager.HideAdditional<PremiumStoreHudMediator>();
        };
    }

    private void View_DebugOnTutorialSkipRequested()
    {
        _gameModel.TutorialCompleted = true;
        _gameModel.SkipTutorial = true;
        _gameModel.Save();

        _viewModel.TutorialToggleVisible = _gameModel.TutorialCompleted;
        _viewModel.TutorialToggleChecked = _gameModel.SkipTutorial;
        _viewModel.SetChanged();
    }
}
