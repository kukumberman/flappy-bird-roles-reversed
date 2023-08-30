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
}

public sealed class SettingsHudView : BaseHudWithModel<SettingsHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<float> OnSensitivitySliderChanged;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Slider _sliderSensitivity;

    [SerializeField]
    private PopupHudViewAnimated _popupAnimated;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _sliderSensitivity.onValueChanged.AddListener(SliderSensitivityOnChanged);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _sliderSensitivity.onValueChanged.RemoveListener(SliderSensitivityOnChanged);
    }

    protected override void OnApplyModel(SettingsHudModel model)
    {
        _sliderSensitivity.minValue = 0;
        _sliderSensitivity.maxValue = 1;
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);
    }

    protected override void OnModelChanged(SettingsHudModel model)
    {
        _sliderSensitivity.SetValueWithoutNotify(model.Sensitivity01);
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void SliderSensitivityOnChanged(float value)
    {
        OnSensitivitySliderChanged.SafeInvoke(value);
    }
}

public sealed class SettingsHudMediator : Mediator<SettingsHudView>
{
    public event Action OnClose;

    [Inject]
    private ProjectGameModel _gameModel;

    private SettingsHudModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnSensitivitySliderChanged += View_OnSensitivitySliderChanged;

        _viewModel = new SettingsHudModel() { Sensitivity01 = _gameModel.Sensitivity01, };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnSensitivitySliderChanged -= View_OnSensitivitySliderChanged;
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
}
