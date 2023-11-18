using System.Collections.Generic;
using Injection;
using UnityEngine;

public sealed class CurrencyCollectionView : MonoBehaviour
{
    [SerializeField]
    private List<CurrencyCollectionItem> _items;

    private CurrencyWallet _wallet;

    private SpriteStorage _spriteStorage;

    private void OnEnable()
    {
        _spriteStorage = Context.Current.Get<SpriteStorage>();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    public void Setup(CurrencyWallet wallet)
    {
        _wallet = wallet;

        Subscribe();
    }

    private void Subscribe()
    {
        for (int i = 0; i < _wallet.Items.Count; i++)
        {
            _wallet.Items[i].OnAmountChanged += CurrencyCollectionView_OnAmountChanged;

            CurrencyCollectionView_OnAmountChanged(_wallet.Items[i]);
        }
    }

    private void Unsubscribe()
    {
        for (int i = 0; i < _wallet.Items.Count; i++)
        {
            _wallet.Items[i].OnAmountChanged -= CurrencyCollectionView_OnAmountChanged;
        }
    }

    private void CurrencyCollectionView_OnAmountChanged(CurrencyItem currencyItem)
    {
        var element = _items.Find(e => e.TargetCurrency == currencyItem.Type);

        if (element != null)
        {
            var key = $"currency_{currencyItem.Type}";
            var sprite = _spriteStorage.Get(key);
            element.UpdateVisual(sprite, currencyItem.Amount);
        }
    }
}
