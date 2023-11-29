using UnityEngine;
using DG.Tweening;
using Text = TMPro.TextMeshPro;

public sealed class FloatingCurrencyPickupText : MonoBehaviour
{
    [SerializeField]
    private Text _txt;

    [SerializeField]
    private string _format = "+{0}<voffset=0.15em><size=0.5em>{1}</size></voffset>";

    [Header("Tween")]
    [SerializeField]
    private float _tweenDuration;

    [SerializeField]
    private float _tweenAlphaDelay;

    [SerializeField]
    private float _heightOffset;

    public void UpdateVisual(CurrencyType currency, int amount)
    {
        _txt.text = string.Format(
            _format,
            amount,
            CurrencyManager.PrettyCurrencyAsSprite(currency)
        );
    }

    public void AnimateAndForget()
    {
        var targetY = transform.position.y + _heightOffset;

        var t1 = transform.DOMoveY(targetY, _tweenDuration);
        var t2 = _txt.DOColor(Color.clear, _tweenDuration).SetDelay(_tweenAlphaDelay);

        var sequence = DOTween.Sequence();
        sequence.Join(t1);
        sequence.Join(t2);
        sequence.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}
