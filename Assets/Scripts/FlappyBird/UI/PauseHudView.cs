using System;
using System.Collections;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project.States;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class PauseHudView : BaseHud
{
    public event Action OnContinue;
    public event Action OnMenuButtonClicked;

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
    }

    protected override void OnDisable()
    {
        _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);

        if (_countdownCoroutine != null)
        {
            StopCoroutine(_countdownCoroutine);
            _countdownCoroutine = null;
        }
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
}

public sealed class PauseHudMediator : Mediator<PauseHudView>
{
    [Inject]
    private PauseManager _pauseManager;

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private GameStateManager _gameStateManager;

    protected override void Show()
    {
        _view.OnContinue += View_OnContinue;
        _view.OnMenuButtonClicked += View_OnMenuButtonClicked;
        _pauseManager.IsPaused = true;
    }

    protected override void Hide()
    {
        _view.OnContinue -= View_OnContinue;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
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
}
