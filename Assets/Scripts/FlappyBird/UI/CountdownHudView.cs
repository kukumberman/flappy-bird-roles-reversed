using Game.Core.UI;
using Game.UI.Hud;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public sealed class CountdownHudView : BaseHud
{
    public event Action OnEnd;

    [SerializeField]
    private int _countdownInSeconds = 3;

    [SerializeField]
    private Text _txtCountdown;

    [SerializeField]
    private CountdownTimerAnimated _countdownAnimated;

    private Coroutine _countdownCoroutine;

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

        OnEnd.SafeInvoke();
    }

    protected override void OnEnable()
    {
        _countdownCoroutine = StartCoroutine(Countdown());
    }

    protected override void OnDisable()
    {
        if (_countdownCoroutine != null)
        {
            StopCoroutine(_countdownCoroutine);
            _countdownCoroutine = null;
        }
    }
}

public sealed class CountdownHudMediator : Mediator<CountdownHudView>
{
    public event Action OnEnd;

    protected override void Show()
    {
        _view.OnEnd += View_OnEnd;
    }

    protected override void Hide()
    {
        _view.OnEnd -= View_OnEnd;
    }

    private void View_OnEnd()
    {
        OnEnd.SafeInvoke();
    }
}
