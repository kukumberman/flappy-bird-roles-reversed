using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Kukumberman.SecuredVariables;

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
        get
        {
            if (_securedVar == null)
            {
                _securedVar = new SecuredInt32(_amount);
            }
            return _securedVar.Value;
        }
        set
        {
            if (_securedVar == null)
            {
                _securedVar = new SecuredInt32(value);
            }
            else
            {
                _securedVar.Value = value;
            }
            OnAmountChanged.SafeInvoke(this);
        }
    }

    [SerializeField]
    private int _amount;

    private SecuredInt32 _securedVar;

    public void SetValueWithoutNotify(int value)
    {
        if (_securedVar == null)
        {
            _securedVar = new SecuredInt32(value);
        }
        else
        {
            _securedVar.Value = value;
        }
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
