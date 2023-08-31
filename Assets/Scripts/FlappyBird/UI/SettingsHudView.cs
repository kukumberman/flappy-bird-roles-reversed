using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project;
using UnityEngine;
using UnityEngine.UI;

public sealed class SettingsHudModel : Observable
{
    public float Sensitivity01;
    public float SfxVolume01;
    public float MusicVolume01;
    public bool IsSfxEnabled;
    public bool IsMusicEnabled;
}

public sealed class SettingsHudView : BaseHudWithModel<SettingsHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<float> OnSensitivitySliderChanged;
    public event Action<float> OnSfxVolumeSliderChanged;
    public event Action<float> OnMusicVolumeSliderChanged;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Slider _sliderSensitivity;

    [SerializeField]
    private Slider _sliderSfxVolume;

    [SerializeField]
    private Slider _sliderMusicVolume;

    [SerializeField]
    private PopupHudViewAnimated _popupAnimated;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _sliderSensitivity.onValueChanged.AddListener(SliderSensitivityOnChanged);
        _sliderSfxVolume.onValueChanged.AddListener(SliderSfxVolumeOnChanged);
        _sliderMusicVolume.onValueChanged.AddListener(SliderMusicVolumeOnChanged);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _sliderSensitivity.onValueChanged.RemoveListener(SliderSensitivityOnChanged);
        _sliderSfxVolume.onValueChanged.RemoveListener(SliderSfxVolumeOnChanged);
        _sliderMusicVolume.onValueChanged.RemoveListener(SliderMusicVolumeOnChanged);
    }

    protected override void OnApplyModel(SettingsHudModel model)
    {
        _sliderSensitivity.minValue = 0;
        _sliderSensitivity.maxValue = 1;
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);

        _sliderSfxVolume.minValue = 0;
        _sliderSfxVolume.maxValue = 1;
        _sliderSfxVolume.SetValueWithoutNotify(model.SfxVolume01);
        _sliderSfxVolume.interactable = model.IsSfxEnabled;

        _sliderMusicVolume.minValue = 0;
        _sliderMusicVolume.maxValue = 1;
        _sliderMusicVolume.SetValueWithoutNotify(model.MusicVolume01);
        _sliderMusicVolume.interactable = model.IsMusicEnabled;
    }

    protected override void OnModelChanged(SettingsHudModel model)
    {
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);
        _sliderSfxVolume.SetValueWithoutNotify(model.SfxVolume01);
        _sliderMusicVolume.SetValueWithoutNotify(model.MusicVolume01);
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void SliderSensitivityOnChanged(float value)
    {
        OnSensitivitySliderChanged.SafeInvoke(value);
    }

    private void SliderSfxVolumeOnChanged(float value)
    {
        OnSfxVolumeSliderChanged.SafeInvoke(value);
    }

    private void SliderMusicVolumeOnChanged(float value)
    {
        OnMusicVolumeSliderChanged.SafeInvoke(value);
    }
}

public sealed class SettingsHudMediator : Mediator<SettingsHudView>
{
    public event Action OnClose;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private SettingsManager _settingsManager;

    private SettingsHudModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnSensitivitySliderChanged += View_OnSensitivitySliderChanged;
        _view.OnSfxVolumeSliderChanged += View_OnSfxVolumeSliderChanged;
        _view.OnMusicVolumeSliderChanged += View_OnMusicVolumeSliderChanged;

        _viewModel = new SettingsHudModel()
        {
            Sensitivity01 = Mathf.Clamp01(_gameModel.Sensitivity01),
            SfxVolume01 = _settingsManager.SfxVolume01,
            MusicVolume01 = _settingsManager.MusicVolume01,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
            IsMusicEnabled = _gameModel.IsMusicEnabled,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnSensitivitySliderChanged -= View_OnSensitivitySliderChanged;
        _view.OnSfxVolumeSliderChanged -= View_OnSfxVolumeSliderChanged;
        _view.OnMusicVolumeSliderChanged -= View_OnMusicVolumeSliderChanged;
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnSensitivitySliderChanged(float value)
    {
        _gameModel.Sensitivity01 = Mathf.Clamp01(value);
        _gameModel.Save();

        _viewModel.Sensitivity01 = _gameModel.Sensitivity01;
        _viewModel.SetChanged();
    }

    private void View_OnSfxVolumeSliderChanged(float value)
    {
        _settingsManager.SfxVolume01 = value;
        _settingsManager.Save();

        _viewModel.SfxVolume01 = _settingsManager.SfxVolume01;
        _viewModel.SetChanged();
    }

    private void View_OnMusicVolumeSliderChanged(float value)
    {
        _settingsManager.MusicVolume01 = value;
        _settingsManager.Save();

        _viewModel.MusicVolume01 = _settingsManager.MusicVolume01;
        _viewModel.SetChanged();
    }
}
