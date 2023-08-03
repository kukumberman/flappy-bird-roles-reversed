using System;
using UnityEngine;
using DG.Tweening;

public sealed class TutorialHudViewAnimated : MonoBehaviour
{
    [SerializeField]
    private float _firstTweenDuration;

    [SerializeField]
    private float _tweenPauseDelay;

    [SerializeField]
    private float _secondTweenDuration;

    [SerializeField]
    private Transform _panelContent;

    [SerializeField]
    private CanvasGroup _panelCanvasGroup;

    [SerializeField]
    private CanvasGroup _btnOkCanvasGroup;

    [SerializeField]
    private AnimationCurve _curveAlpha;

    [SerializeField]
    private AnimationCurve _curveScale;

    private float _tweenProgress01;

    private Sequence _sequence;

    private void OnDisable()
    {
        KillTween();
    }

    public void DoAnimation()
    {
        KillTween();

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
            _firstTweenDuration
        );

        Action<bool> showButton = (active) =>
        {
            _btnOkCanvasGroup.alpha = active ? 1 : 0;
            _btnOkCanvasGroup.interactable = true;
            _btnOkCanvasGroup.blocksRaycasts = active;
        };

        showButton(false);

        var tween2 = _btnOkCanvasGroup
            .DOFade(1, _secondTweenDuration)
            .OnComplete(() =>
            {
                showButton(true);
            });

        _sequence.Append(tween1);
        _sequence.AppendInterval(_tweenPauseDelay);
        _sequence.Append(tween2);
    }

    private void KillTween()
    {
        if (_sequence != null)
        {
            _sequence.Kill();
            _sequence = null;
        }
    }
}
