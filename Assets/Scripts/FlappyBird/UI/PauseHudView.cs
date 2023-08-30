using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project;
using Project.States;
using UnityEngine;
using UnityEngine.UI;

public sealed class PauseHudModel : Observable
{
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public float Sensitivity01;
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
}

public sealed class PauseHudMediator : Mediator<PauseHudView>
{
    public event Action OnContinueClicked;
    public event Action OnMenuClicked;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private AudioManager _audioManager;

    [Inject]
    private InputManager _inputManager;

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
        };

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

    private void View_OnSensitivitySliderChanged(float value)
    {
        _viewModel.Sensitivity01 = value;
        _viewModel.SetChanged();

        _inputManager.SetSensitivity01(value);

        _gameModel.Sensitivity01 = value;
        _gameModel.Save();
    }
}
