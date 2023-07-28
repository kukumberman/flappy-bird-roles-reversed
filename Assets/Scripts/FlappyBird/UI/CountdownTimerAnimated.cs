using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public sealed class CountdownTimerAnimated : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private float _tweenDuration;

    [SerializeField]
    private float _maxScale;

    [SerializeField]
    private float _maxAngle;

    private readonly List<Tween> _tweens = new();

    private void OnDisable()
    {
        KillTween();
    }

    public void Animate()
    {
        KillTween();

        _canvasGroup.alpha = 0;
        _canvasGroup.transform.localScale = Vector3.one * _maxScale;
        _canvasGroup.transform.rotation = Quaternion.AngleAxis(_maxAngle, Vector3.forward);

        _tweens.Add(_canvasGroup.DOFade(1, _tweenDuration));
        _tweens.Add(_canvasGroup.transform.DOScale(Vector3.one, _tweenDuration));
        _tweens.Add(
            _canvasGroup.transform.DORotateQuaternion(
                Quaternion.AngleAxis(0, Vector3.forward),
                _tweenDuration
            )
        );
    }

    private void KillTween()
    {
        foreach (var t in _tweens)
        {
            t.Kill();
        }

        _tweens.Clear();
    }
}
