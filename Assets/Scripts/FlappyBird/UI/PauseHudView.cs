using System;
using System.Collections;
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
using Text = TMPro.TextMeshProUGUI;

public sealed class PauseHudModel : Observable
{
    public bool IsMusicEnabled;
    public bool IsSfxEnabled;
}

public sealed class PauseHudView : BaseHudWithModel<PauseHudModel>
{
    public event Action OnContinue;
    public event Action OnMenuButtonClicked;
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;

    [SerializeField]
    private int _countdownInSeconds = 3;

    [SerializeField]
    private Button _btnContinue;

    [SerializeField]
    private Button _btnMenu;

    [SerializeField]
    private Text _txtCountdown;

    [SerializeField]
    private GameObject _pauseContainer;

    [SerializeField]
    private GameObject _countdownContainer;

    [SerializeField]
    private SoundButtonsView _soundButtonsView;

    [SerializeField]
    private CountdownTimerAnimated _countdownAnimated;

    private Coroutine _countdownCoroutine;

    private void Awake()
    {
        _pauseContainer.SetActive(true);
        _countdownContainer.SetActive(false);
    }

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

        if (_countdownCoroutine != null)
        {
            StopCoroutine(_countdownCoroutine);
            _countdownCoroutine = null;
        }
    }

    protected override void OnModelChanged(PauseHudModel model)
    {
        _soundButtonsView.UpdateVisual(model.IsSfxEnabled, model.IsMusicEnabled);
    }

    private void ButtonContinueClickHandler()
    {
        _pauseContainer.SetActive(false);
        _countdownContainer.SetActive(true);

        _countdownCoroutine = StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        var countdown = _countdownInSeconds;

        var wait = new WaitForSeconds(1);

        while (countdown > 0)
        {
            _txtCountdown.text = $"{countdown}";
            countdown -= 1;
            if (_countdownAnimated != null)
            {
                _countdownAnimated.Animate();
            }
            yield return wait;
        }

        HideAndContinue();
    }

    private void HideAndContinue()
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
    [Inject]
    private PauseManager _pauseManager;

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private GameStateManager _gameStateManager;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private AudioManager _audioManager;

    private PauseHudModel _viewModel;

    protected override void Show()
    {
        _view.OnContinue += View_OnContinue;
        _view.OnMenuButtonClicked += View_OnMenuButtonClicked;
        _view.OnSfxButtonClicked += View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked += View_OnMusicButtonClicked;

        _pauseManager.IsPaused = true;

        _viewModel = new PauseHudModel()
        {
            IsMusicEnabled = _gameModel.IsMusicEnabled,
            IsSfxEnabled = _gameModel.IsSfxEnabled,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnContinue -= View_OnContinue;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        _view.OnSfxButtonClicked -= View_OnSfxButtonClicked;
        _view.OnMusicButtonClicked -= View_OnMusicButtonClicked;

        _pauseManager.IsPaused = false;
    }

    private void View_OnContinue()
    {
        HideSelf();
    }

    private void View_OnMenuButtonClicked()
    {
        HideSelf();
        _gameStateManager.SwitchToState(new MainMenuState());
    }

    private void HideSelf()
    {
        _hudManager.HideAdditional<PauseHudMediator>();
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
