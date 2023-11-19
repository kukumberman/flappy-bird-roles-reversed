using System;
using UnityEngine.Purchasing;

public sealed class EmptyInAppPurchasingManager : IInAppPurchasingManager
{
    public event Action OnInitializedEvent;
    public event Action<string> OnPurchaseSucceeded;
    public event Action<string> OnPurchaseFailedEvent;

    public bool IsInitialized { get; private set; }

    public bool AlwaysPurchaseSuccessfully;
    public bool IsNextProductAlreadyPurchased;

    public void Initialize()
    {
        IsInitialized = true;
        OnInitializedEvent.SafeInvoke();
    }

    public void Purchase(string id)
    {
        if (AlwaysPurchaseSuccessfully)
        {
            OnPurchaseSucceeded.SafeInvoke(id);
        }
        else
        {
            OnPurchaseFailedEvent.SafeInvoke(id);
        }
    }

    public Product GetProduct(string id)
    {
        return null;
    }

    public bool TryGetProductPrice(string id, out string price)
    {
        price = $"[{id}]";

        return true;
    }

    public bool IsProductAlreadyPurchased(string id)
    {
        var purchased = IsNextProductAlreadyPurchased;
        IsNextProductAlreadyPurchased = false;
        return purchased;
    }
}
