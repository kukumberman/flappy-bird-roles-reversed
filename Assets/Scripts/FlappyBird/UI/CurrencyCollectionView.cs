using System.Collections.Generic;
using Injection;
using UnityEngine;
using DG.Tweening;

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
        KillTween();

        UnsubscribeIfNeeded();
    }

    public void Setup(CurrencyWallet wallet)
    {
        _wallet = wallet;

        Subscribe();
    }

    public void Lerp(CurrencyWallet mainWallet, CurrencyWallet gameplayWallet)
    {
        for (int i = 0; i < mainWallet.Items.Count; i++)
        {
            CurrencyCollectionView_OnAmountChanged(mainWallet.Items[i]);
        }

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            var startCurrency = mainWallet.GetCurrency(item.TargetCurrency).Amount;
            var collectedCurrency = gameplayWallet.GetCurrency(item.TargetCurrency).Amount;
            var endCurrency = startCurrency + collectedCurrency;

            if (startCurrency != endCurrency)
            {
                TweenLerpCurrencyAmount(item, startCurrency, endCurrency);
            }
        }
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

    private void UnsubscribeIfNeeded()
    {
        if (_wallet != null)
        {
            Unsubscribe();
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

    private void TweenLerpCurrencyAmount(CurrencyCollectionItem item, int start, int end)
    {
        var duration = 1f;
        var preDelay = 1f;

        DOTween
            .To(
                () => start,
                (amount) =>
                {
                    item.SetAmount(amount);
                },
                end,
                duration
            )
            .SetDelay(preDelay)
            .OnComplete(() =>
            {
                item.SetAmount(end);
            })
            .SetTarget(this);
    }

    private void KillTween()
    {
        this.DOKill();
    }
}
