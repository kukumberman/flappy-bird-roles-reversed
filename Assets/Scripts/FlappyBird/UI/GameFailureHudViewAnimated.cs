using UnityEngine;
using DG.Tweening;

public sealed class GameFailureHudViewAnimated : MonoBehaviour
{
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

    private float _tweenProgress01;

    private Sequence _sequence;

    private void OnDisable()
    {
        _sequence.Kill();
    }

    [ContextMenu(nameof(DoAnimation))]
    public void DoAnimation()
    {
        if (_sequence != null)
        {
            _sequence.Kill();
        }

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
    }
}
