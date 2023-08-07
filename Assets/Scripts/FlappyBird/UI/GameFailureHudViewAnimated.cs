using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.Events;

public sealed class GameFailureHudViewAnimated : MonoBehaviour
{
    public UnityEvent OnCompleted;

    [SerializeField]
    private Transform _panelContent;

    [SerializeField]
    private CanvasGroup _panelCanvasGroup;

    [SerializeField]
    private Transform _btnContent;

    [SerializeField]
    private CanvasGroup _btnCanvasGroup;

    [SerializeField]
    private float _firstTweenDuration;

    [SerializeField]
    private float _tweenPauseDuration;

    [SerializeField]
    private float _secondTweenDuration;

    [SerializeField]
    private AnimationCurve _curveAlpha;

    [SerializeField]
    private AnimationCurve _curveScale;

    [Space]
    [SerializeField]
    private Image _imgFade;

    [SerializeField]
    private float _fadeDuration;

    private float _tweenProgress01;

    private Sequence _sequence;

    private Tween _fadeTween;

    private void OnDisable()
    {
        _sequence.Kill();
        if (_fadeTween != null)
        {
            _fadeTween.Kill();
        }
    }

    [ContextMenu(nameof(DoAnimation))]
    public void DoAnimation()
    {
        if (_sequence != null)
        {
            _sequence.Kill();
        }

        DoFade();

        _tweenProgress01 = 0;

        _panelContent.localScale = Vector3.zero;
        _panelCanvasGroup.alpha = 0;

        _btnContent.gameObject.SetActive(false);
        _btnCanvasGroup.alpha = 0;

        _sequence = DOTween.Sequence();

        var tween1 = DOTween
            .To(
                () => _tweenProgress01,
                (value) =>
                {
                    _tweenProgress01 = value;
                    _panelContent.localScale = Vector3.one * _curveScale.Evaluate(_tweenProgress01);
                    _panelCanvasGroup.alpha = _curveAlpha.Evaluate(_tweenProgress01);
                },
                1,
                _firstTweenDuration
            )
            .OnComplete(() =>
            {
                _btnContent.gameObject.SetActive(true);
            });

        var tween2 = _btnCanvasGroup.DOFade(1, _secondTweenDuration);

        _sequence.Append(tween1);
        _sequence.AppendInterval(_tweenPauseDuration);
        _sequence.Append(tween2);
        _sequence.OnComplete(() =>
        {
            OnCompleted?.Invoke();
        });
    }

    private void DoFade()
    {
        var targetColor = Color.black;
        targetColor.a = 0.5f;

        _imgFade.color = Color.clear;
        _fadeTween = _imgFade.DOColor(targetColor, _fadeDuration);
    }
}
