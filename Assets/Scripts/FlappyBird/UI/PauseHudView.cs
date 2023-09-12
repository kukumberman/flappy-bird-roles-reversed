using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class PauseHudModel : Observable
{
    public sealed class Localization
    {
        public string Title;
        public string Continue;
        public string Menu;
        public string Sensitivity;
    }

    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public float Sensitivity01;
    public Localization I18N;
}

public sealed class PauseHudView : BaseHudWithModel<PauseHudModel>
{
    public event Action OnContinue;
    public event Action OnMenuButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;
    public event Action<float> OnSensitivitySliderChanged;

    [SerializeField]
    private Button _btnContinue;

    [SerializeField]
    private Button _btnMenu;

    [SerializeField]
    private SoundButtonsView _soundButtonsView;

    [SerializeField]
    private Slider _sliderSensitivity;

    [Header("Localization")]
    [SerializeField]
    private Text _txtTitle;

    [SerializeField]
    private Text _txtContinue;

    [SerializeField]
    private Text _txtMenu;

    [SerializeField]
    private Text _txtSensitivity;

    protected override void OnEnable()
    {
        _btnContinue.onClick.AddListener(ButtonContinueClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
        _soundButtonsView.OnSfxButtonClicked += ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked += ButtonMusicClickHandler;
        _sliderSensitivity.onValueChanged.AddListener(SliderSensitivityOnChanged);
    }

    protected override void OnDisable()
    {
        _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
        _soundButtonsView.OnSfxButtonClicked -= ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked -= ButtonMusicClickHandler;
        _sliderSensitivity.onValueChanged.RemoveListener(SliderSensitivityOnChanged);
    }

    protected override void OnApplyModel(PauseHudModel model)
    {
        _sliderSensitivity.minValue = 0;
        _sliderSensitivity.maxValue = 1;
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);

        UpdateLocalizedText();
    }

    protected override void OnModelChanged(PauseHudModel model)
    {
        _soundButtonsView.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);
    }

    private void ButtonContinueClickHandler()
    {
        OnContinue.SafeInvoke();
    }

    private void ButtonMenuClickHandler()
    {
        OnMenuButtonClicked.SafeInvoke();
    }

    private void ButtonSfxClickHandler()
    {
        OnSfxButtonClicked.SafeInvoke();
    }

    private void ButtonMusicClickHandler()
    {
        OnMusicButtonClicked.SafeInvoke();
    }

    private void SliderSensitivityOnChanged(float value)
    {
        OnSensitivitySliderChanged.SafeInvoke(value);
    }

    private void UpdateLocalizedText()
    {
        _txtTitle.text = Model.I18N.Title;
        _txtContinue.text = Model.I18N.Continue;
        _txtMenu.text = Model.I18N.Menu;
        _txtSensitivity.text = Model.I18N.Sensitivity;
    }
}

public sealed class PauseHudMediator : Mediator<PauseHudView>
{
    public event Action OnContinueClicked;
    public event Action OnMenuClicked;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private SettingsManager _settingsManager;

    [Inject]
    private InputManager _inputManager;

    [Inject]
    private LocalizationManager _localizationManager;

    private PauseHudModel _viewModel;

    protected override void Show()
    {
        _view.OnContinue += View_OnContinue;
        _view.OnMenuButtonClicked += View_OnMenuButtonClicked;
        _view.OnSfxButtonClicked += View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked += View_OnMusicButtonClicked;
        _view.OnSensitivitySliderChanged += View_OnSensitivitySliderChanged;

        _viewModel = new PauseHudModel()
        {
            IsMusicEnabled = _gameModel.IsMusicEnabled,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
            Sensitivity01 = _gameModel.Sensitivity01,
            I18N = new PauseHudModel.Localization(),
        };

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnContinue -= View_OnContinue;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;
        _view.OnSensitivitySliderChanged -= View_OnSensitivitySliderChanged;
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Title = _localizationManager.GetValue("pause_title");
        _viewModel.I18N.Continue = _localizationManager.GetValue("pause_continue");
        _viewModel.I18N.Menu = _localizationManager.GetValue("pause_menu");
        _viewModel.I18N.Sensitivity = _localizationManager.GetValue("pause_sensitivity");
    }

    private void View_OnContinue()
    {
        OnContinueClicked.SafeInvoke();
    }

    private void View_OnMenuButtonClicked()
    {
        OnMenuClicked.SafeInvoke();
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

    private void View_OnSensitivitySliderChanged(float value)
    {
        _viewModel.Sensitivity01 = value;
        _viewModel.SetChanged();

        _inputManager.SetSensitivity01(value);

        _gameModel.Sensitivity01 = value;
        _gameModel.Save();
    }
}
