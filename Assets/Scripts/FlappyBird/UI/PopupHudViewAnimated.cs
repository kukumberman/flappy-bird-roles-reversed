using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public sealed class PopupHudViewAnimated : MonoBehaviour
{
    [SerializeField]
    private float _tweenDuration;

    [SerializeField]
    private float _fadeDuration;

    [SerializeField]
    private Transform _panelContent;

    [SerializeField]
    private CanvasGroup _panelCanvasGroup;

    [SerializeField]
    private Image _imgFade;

    [SerializeField]
    private AnimationCurve _curveAlpha;

    [SerializeField]
    private AnimationCurve _curveScale;

    [Header("Debug")]
    [SerializeField]
    private bool _isDebug;

    [Range(0, 1)]
    [SerializeField]
    private float _debugTime01;

    private float _tweenProgress01;

    private Tween _fadeTween;
    private Sequence _sequence;

    private void Awake()
    {
        _isDebug = false;
    }

    private void OnDisable()
    {
        KillTween();
    }

    private void Update()
    {
        if (_isDebug)
        {
            HandleAnimation(_debugTime01);
        }
    }

    public void DoAnimation()
    {
        DoAnimation(true, null);
    }

    public void DoHideAnimation(Action onComplete)
    {
        DoAnimation(false, onComplete);
    }

    private void DoAnimation(bool startToEnd, Action onComplete)
    {
        var delay = startToEnd ? 0 : 0f;
        var start = startToEnd ? 0 : 1f;
        var end = startToEnd ? 1 : 0f;
        var duration = startToEnd ? _tweenDuration : _tweenDuration * 0.75f;

        KillTween();

        if (start < end)
        {
            DoFadeIn();
        }
        else
        {
            DoFadeOut();
        }

        _tweenProgress01 = start;

        HandleAnimation(_tweenProgress01);

        _sequence = DOTween.Sequence();

        var tween1 = DOTween.To(
            () => _tweenProgress01,
            (value) =>
            {
                _tweenProgress01 = value;
                HandleAnimation(_tweenProgress01);
            },
            end,
            duration
        );

        _sequence.SetDelay(delay);
        _sequence.Append(tween1);

        if (onComplete != null)
        {
            _sequence.OnComplete(() => onComplete());
        }
    }

    private void HandleAnimation(float time01)
    {
        _panelContent.localScale = Vector3.one * _curveScale.Evaluate(time01);
        _panelCanvasGroup.alpha = _curveAlpha.Evaluate(time01);
    }

    private void KillTween()
    {
        if (_sequence != null)
        {
            _sequence.Kill();
            _sequence = null;
        }

        if (_fadeTween != null)
        {
            _fadeTween.Kill();
            _fadeTween = null;
        }
    }

    private void DoFadeIn()
    {
        _imgFade.color = Color.clear;
        _fadeTween = _imgFade.DOColor(GetFadeColor(), _fadeDuration);
    }

    private void DoFadeOut()
    {
        _imgFade.color = GetFadeColor();
        _fadeTween = _imgFade.DOColor(Color.clear, _fadeDuration);
    }

    private static Color GetFadeColor()
    {
        var targetColor = Color.black;
        targetColor.a = 0.5f;

        return targetColor;
    }
}
