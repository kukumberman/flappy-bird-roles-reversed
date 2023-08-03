using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public sealed class SupportUsHudViewAnimated : MonoBehaviour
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

    private float _tweenProgress01;

    private Tween _fadeTween;
    private Sequence _sequence;

    private void OnDisable()
    {
        KillTween();
    }

    public void DoAnimation()
    {
        KillTween();

        DoFade();

        _tweenProgress01 = 0;

        _panelContent.localScale = Vector3.zero;
        _panelCanvasGroup.alpha = 0;

        _sequence = DOTween.Sequence();

        var tween1 = DOTween.To(
            () => _tweenProgress01,
            (value) =>
            {
                _tweenProgress01 = value;
                _panelContent.localScale = Vector3.one * _curveScale.Evaluate(_tweenProgress01);
                _panelCanvasGroup.alpha = _curveAlpha.Evaluate(_tweenProgress01);
            },
            1,
            _tweenDuration
        );

        _sequence.Append(tween1);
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

    private void DoFade()
    {
        var targetColor = Color.black;
        targetColor.a = 0.5f;

        _imgFade.color = Color.clear;
        _fadeTween = _imgFade.DOColor(targetColor, _fadeDuration);
    }
}
