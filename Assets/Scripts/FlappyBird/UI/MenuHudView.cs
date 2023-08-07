using System;
using Core;
using Game.Core.UI;
using Game.Enums;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project;
using Project.Enums;
using Project.States;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class MenuHudModel : Observable
{
    public int MaxScore;
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public bool SupportVisible;
    public bool TutorialToggleVisible;
    public bool TutorialToggleChecked;
    public Sprite LogoSprite;
    public InputType InputType;
}

public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
{
    public event Action OnPlayButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;
    public event Action OnSupportButtonClicked;
    public event Action<bool> OnToggleValueChanged;

    [SerializeField]
    private Image _imgLogo;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnPlay;

    [SerializeField]
    private Button _btnSupport;

    [SerializeField]
    private Toggle _tutorialToggle;

    [SerializeField]
    private SoundButtonsView _soundButtonsView;

    [SerializeField]
    private Text _inputText;

    private InputType _previousInputType;

    protected override void OnEnable()
    {
        _btnPlay.onClick.AddListener(ButtonPlayClickHandler);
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
        _tutorialToggle.onValueChanged.RemoveListener(ToggleTutorialValueChanged);
        _soundButtonsView.OnSfxButtonClicked -= ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked -= ButtonMusicClickHandler;

        if (_btnSupport != null)
        {
            _btnSupport.onClick.RemoveListener(ButtonSupportClickHandler);
        }
    }

    protected override void OnApplyModel(MenuHudModel model)
    {
        _previousInputType = model.InputType;
        UpdateInput();
    }

    protected override void OnModelChanged(MenuHudModel model)
    {
        _txtMaxScore.text = $"{model.MaxScore}";
        _soundButtonsView.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);
        _tutorialToggle.gameObject.SetActive(model.TutorialToggleVisible);
        _tutorialToggle.SetIsOnWithoutNotify(model.TutorialToggleChecked);

        if (_btnSupport != null)
        {
            _btnSupport.gameObject.SetActive(model.SupportVisible);
        }

        _imgLogo.sprite = model.LogoSprite;

        if (model.InputType != _previousInputType)
        {
            _previousInputType = model.InputType;

            UpdateInput();
        }
    }

    private void UpdateInput()
    {
        HudWithSelection.UpdateHudView(gameObject, Model.InputType);

        if (_inputText != null)
        {
            _inputText.text = $"Current input type: {Model.InputType}";
        }
    }

    private void ButtonPlayClickHandler()
    {
        OnPlayButtonClicked.SafeInvoke();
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

    private void ToggleTutorialValueChanged(bool isOn)
    {
        OnToggleValueChanged.SafeInvoke(isOn);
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
    private AudioManager _audioManager;

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private AdblockManager _adblockManager;

    [Inject]
    private SpriteStorage _spriteStorage;

    [Inject]
    private IInAppPurchasingManager _inAppPurchasingManager;

    [Inject]
    private InputManager _inputManager;

    private MenuHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
        _view.OnSfxButtonClicked += View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked += View_OnMusicButtonClicked;
        _view.OnToggleValueChanged += View_OnToggleValueChanged;
        _view.OnSupportButtonClicked += View_OnSupportButtonClicked;

        _adblockManager.OnChanged += AdblockManager_OnChanged;
        _inAppPurchasingManager.OnInitializedEvent += InAppPurchasingManager_OnInitializedEvent;

        _inputManager.OnInputTypeChanged += InputManager_OnInputTypeChanged;

        _viewModel = new MenuHudModel
        {
            MaxScore = _scoreManager.MaxScore,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
            IsMusicEnabled = _gameModel.IsMusicEnabled,
            SupportVisible = IsSupportVisible(),
            TutorialToggleVisible = IsTutorialToggleVisible(),
            TutorialToggleChecked = _gameModel.SkipTutorial,
            LogoSprite = GetLogoSprite(),
            InputType = _inputManager.InputType,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;
        _view.OnToggleValueChanged -= View_OnToggleValueChanged;
        _view.OnSupportButtonClicked -= View_OnSupportButtonClicked;

        _adblockManager.OnChanged -= AdblockManager_OnChanged;
        _inAppPurchasingManager.OnInitializedEvent -= InAppPurchasingManager_OnInitializedEvent;

        _inputManager.OnInputTypeChanged -= InputManager_OnInputTypeChanged;
    }

    private void InputManager_OnInputTypeChanged()
    {
        _viewModel.InputType = _inputManager.InputType;
        _viewModel.SetChanged();
    }

    private void AdblockManager_OnChanged()
    {
        _viewModel.SupportVisible = IsSupportVisible();
        _viewModel.SetChanged();
    }

    private void InAppPurchasingManager_OnInitializedEvent()
    {
        _viewModel.SupportVisible = IsSupportVisible();
        _viewModel.SetChanged();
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
        if (_gameModel.SkipTutorial || _hudManager.Orientation != HudOrientation.Vertical)
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }
        else
        {
            _gameStateManager.SwitchToState(new TutorialState());
        }
    }

    private void View_OnSfxButtonClicked()
    {
        _gameModel.IsSfxEnabled = !_gameModel.IsSfxEnabled;
        _gameModel.Save();
        _viewModel.IsSfxEnabled = _gameModel.IsSfxEnabled;
        _viewModel.SetChanged();
        _audioManager.SetSfxState(_gameModel.IsSfxEnabled);
    }

    private void View_OnMusicButtonClicked()
    {
        _gameModel.IsMusicEnabled = !_gameModel.IsMusicEnabled;
        _gameModel.Save();
        _viewModel.IsMusicEnabled = _gameModel.IsMusicEnabled;
        _viewModel.SetChanged();
        _audioManager.SetMusicState(_gameModel.IsMusicEnabled);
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
}
