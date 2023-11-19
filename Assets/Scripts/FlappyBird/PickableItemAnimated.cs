using UnityEngine;
using DG.Tweening;

public sealed class PickableItemAnimated : MonoBehaviour
{
    [Header("Tween")]
    [SerializeField]
    private bool _autoPlay;

    [SerializeField]
    private Transform _origin;

    [SerializeField]
    private float _tweenDuration;

    [SerializeField]
    private AnimationCurve _curveScale;

    [Header("Debug")]
    [SerializeField]
    private bool _isDebug;

    [Range(0, 1)]
    [SerializeField]
    private float _debugTime01;

    private Tween _tween;

    private void OnEnable()
    {
        if (_autoPlay)
        {
            PlayAnimation();
        }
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

    private void KillTween()
    {
        if (_tween != null)
        {
            _tween.Kill();
            _tween = null;
        }
    }

    private void PlayAnimation()
    {
        KillTween();

        _tween = DOTween.To(
            () => 0,
            (value01) =>
            {
                HandleAnimation(value01);
            },
            1f,
            _tweenDuration
        );
    }

    private void HandleAnimation(float time01)
    {
        _origin.localScale = Vector3.one * _curveScale.Evaluate(time01);
    }
}
