using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project;
using Project.Enums;
using UnityEngine;
using UnityEngine.UI;

public sealed class PauseHudModel : Observable
{
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
    public InputType InputType;
}

public sealed class PauseHudView : BaseHudWithModel<PauseHudModel>
{
    public event Action OnContinue;
    public event Action OnMenuButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;

    [SerializeField]
    private Button _btnContinue;

    [SerializeField]
    private Button _btnMenu;

    [SerializeField]
    private SoundButtonsView _soundButtonsView;

    private InputType _previousInputType;

    protected override void OnEnable()
    {
        _btnContinue.onClick.AddListener(ButtonContinueClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
        _soundButtonsView.OnSfxButtonClicked += ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked += ButtonMusicClickHandler;
    }

    protected override void OnDisable()
    {
        _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
        _soundButtonsView.OnSfxButtonClicked -= ButtonSfxClickHandler;
        _soundButtonsView.OnMusicButtonClicked -= ButtonMusicClickHandler;
    }

    protected override void OnApplyModel(PauseHudModel model)
    {
        _previousInputType = model.InputType;
        UpdateInput();
    }

    protected override void OnModelChanged(PauseHudModel model)
    {
        _soundButtonsView.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);

        if (model.InputType != _previousInputType)
        {
            _previousInputType = model.InputType;

            UpdateInput();
        }
    }

    private void UpdateInput()
    {
        HudWithSelection.UpdateHudView(gameObject, Model.InputType);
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

        _inputManager.OnInputTypeChanged += InputManager_OnInputTypeChanged;

        _viewModel = new PauseHudModel()
        {
            IsMusicEnabled = _gameModel.IsMusicEnabled,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
            InputType = _inputManager.InputType,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _inputManager.OnInputTypeChanged -= InputManager_OnInputTypeChanged;

        _view.OnContinue -= View_OnContinue;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;
    }

    private void InputManager_OnInputTypeChanged()
    {
        _viewModel.InputType = _inputManager.InputType;
        _viewModel.SetChanged();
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
}
