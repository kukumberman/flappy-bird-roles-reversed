using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum CurrencyType
{
    Coins,
    Diamonds,
}

[Serializable]
public sealed class CurrencyItem
{
    public event Action<CurrencyItem> OnAmountChanged;

    public CurrencyType Type;

    public int Amount
    {
        get => _amount;
        set
        {
            _amount = value;
            OnAmountChanged.SafeInvoke(this);
        }
    }

    [SerializeField]
    private int _amount;

    public void SetValueWithoutNotify(int value)
    {
        _amount = value;
    }
}

[Serializable]
public sealed class CurrencyWallet
{
    public List<CurrencyItem> Items = new List<CurrencyItem>();

    public CurrencyItem GetCurrency(CurrencyType type)
    {
        var item = Items.Find(item => item.Type == type);

        if (item != null)
        {
            return item;
        }

        var newItem = new CurrencyItem { Type = type, Amount = 0, };

        Items.Add(newItem);

        return newItem;
    }
}
