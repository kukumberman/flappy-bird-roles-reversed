using UnityEngine;
using DG.Tweening;
using Text = TMPro.TMP_Text;

public sealed class FloatingCurrencyPickupText : MonoBehaviour
{
    [SerializeField]
    private Text _txt;

    [SerializeField]
    private string _format = "+{0}<voffset=0.15em><size=0.5em>{1}</size></voffset>";

    [Header("Optional")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Header("Tween")]
    [SerializeField]
    private float _tweenMoveDuration;

    [SerializeField]
    private float _tweenAlphaDelay;

    [SerializeField]
    private float _tweenAlphaDuration;

    [SerializeField]
    private float _heightOffset;

    public void UpdateVisual(params object[] args)
    {
        _txt.text = string.Format(_format, args);
    }

    public void AnimateAndForget()
    {
        var targetY = transform.position.y + _heightOffset;

        var t1 = transform.DOMoveY(targetY, _tweenMoveDuration);
        var t2 = FadeTween();

        var sequence = DOTween.Sequence();
        sequence.Join(t1);
        sequence.Join(t2);
        sequence.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    private Tween FadeTween()
    {
        if (_canvasGroup != null)
        {
            return _canvasGroup.DOFade(0, _tweenAlphaDuration).SetDelay(_tweenAlphaDelay);
        }

        return _txt.DOColor(Color.clear, _tweenAlphaDuration).SetDelay(_tweenAlphaDelay);
    }
}
