using UnityEngine;
using DG.Tweening;

public sealed class ExclamationMarkView : MonoBehaviour
{
    [SerializeField]
    private ExclamationMarkProperties _props;

    [SerializeField]
    private Transform _content;

    private float _tweenProgess01;

    public void SetActive(bool active)
    {
        if (active)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    public void SetActiveImmediately(bool active)
    {
        _content.gameObject.SetActive(active);
    }

    private void Show()
    {
        _content.gameObject.SetActive(true);

        DoTween(0, 1);
    }

    private void Hide()
    {
        DoTween(1, 0)
            .OnComplete(() =>
            {
                _content.gameObject.SetActive(false);
            });
    }

    private Tweener DoTween(float startValue, float endValue)
    {
        _tweenProgess01 = startValue;
        TweenProgressUpdate();

        return DOTween.To(
            () => _tweenProgess01,
            (value) =>
            {
                _tweenProgess01 = value;
                TweenProgressUpdate();
            },
            endValue,
            _props.Duration
        );
    }

    private void TweenProgressUpdate()
    {
        _content.localScale =
            _props.MaxScale * _props.ScaleCurve.Evaluate(_tweenProgess01) * Vector3.one;

        var angle = _props.RotationCurve.Evaluate(_tweenProgess01) * _props.AnimationMaxDegree;

        var time = _tweenProgess01 * _props.RotationFrequency * Mathf.PI;
        angle = Mathf.Sin(time) * _props.AnimationMaxDegree;

        _content.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
