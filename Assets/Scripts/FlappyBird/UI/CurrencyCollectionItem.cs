using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class CurrencyCollectionItemModel : Observable
{
    public CurrencyType Currency;
    public Sprite Sprite;
    public int Amount;
}

public sealed class CurrencyCollectionItem : BehaviourWithModel<CurrencyCollectionItemModel>
{
    [SerializeField]
    private CurrencyType _targetCurrency;

    [SerializeField]
    private Image _img;

    [SerializeField]
    private Text _txtAmount;

    public CurrencyType TargetCurrency => _targetCurrency;

    protected override void OnModelChanged(CurrencyCollectionItemModel model)
    {
        _img.sprite = model.Sprite;
        _txtAmount.text = $"{model.Amount}";
    }

    public void UpdateVisual(Sprite sprite, int amount)
    {
        SetSprite(sprite);
        SetAmount(amount);
    }

    public void SetSprite(Sprite sprite)
    {
        _img.sprite = sprite;
    }

    public void SetAmount(int amount)
    {
        _txtAmount.text = $"{amount}";
    }
}
