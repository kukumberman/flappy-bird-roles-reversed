using System;
using System.Collections;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public sealed class CountdownHudModel : Observable
{
    public sealed class Localization
    {
        public string Title;
    }

    public Localization I18N;
}

public sealed class CountdownHudView : BaseHudWithModel<CountdownHudModel>
{
    public event Action OnEnd;
    public event Action OnTick;

    [SerializeField]
    private AudioClip _audioClip;

    [SerializeField]
    private int _countdownInSeconds = 3;

    [SerializeField]
    private Text _txtCountdown;

    [SerializeField]
    private CountdownTimerAnimated _countdownAnimated;

    [Header("Localization")]
    [SerializeField]
    private Text _txtTitle;

    private Coroutine _countdownCoroutine;

    public AudioClip AudioClip => _audioClip;

    protected override void OnEnable() { }

    protected override void OnDisable() { }

    private IEnumerator Countdown()
    {
        var countdown = _countdownInSeconds;

        var wait = new WaitForSeconds(1);

        while (countdown > 0)
        {
            _txtCountdown.text = $"{countdown}";
            OnTick.SafeInvoke();
            countdown -= 1;
            if (_countdownAnimated != null)
            {
                _countdownAnimated.Animate();
            }
            yield return wait;
        }

        OnEnd.SafeInvoke();
    }

    public void RunCoroutine()
    {
        _countdownCoroutine = StartCoroutine(Countdown());
    }

    public void DisposeCoroutine()
    {
        if (_countdownCoroutine != null)
        {
            StopCoroutine(_countdownCoroutine);
            _countdownCoroutine = null;
        }
    }

    protected override void OnModelChanged(CountdownHudModel model)
    {
        _txtTitle.text = model.I18N.Title;
    }
}

public sealed class CountdownHudMediator : Mediator<CountdownHudView>
{
    public event Action OnEnd;

    [Inject]
    private AudioManager _audioManager;

    [Inject]
    private LocalizationManager _localizationManager;

    protected override void Show()
    {
        _view.OnTick += View_OnTick;
        _view.OnEnd += View_OnEnd;
        _view.RunCoroutine();

        _view.Model = new CountdownHudModel
        {
            I18N = new CountdownHudModel.Localization()
            {
                Title = _localizationManager.GetValue("countdown_timer"),
            },
        };
    }

    protected override void Hide()
    {
        _view.OnTick -= View_OnTick;
        _view.OnEnd -= View_OnEnd;
        _view.DisposeCoroutine();
    }

    private void View_OnEnd()
    {
        OnEnd.SafeInvoke();
    }

    private void View_OnTick()
    {
        _audioManager.PlayOneShot(_view.AudioClip);
    }
}
