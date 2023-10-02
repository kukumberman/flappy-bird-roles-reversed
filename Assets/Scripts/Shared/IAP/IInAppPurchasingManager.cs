using System;

public interface IInAppPurchasingManager
{
    public event Action OnInitializedEvent;
    public event Action<string> OnPurchaseSucceeded;
    public event Action<string> OnPurchaseFailedEvent;

    bool IsInitialized { get; }

    void Initialize();

    bool TryGetProductPrice(string id, out string price);

    bool IsProductAlreadyPurchased(string id);

    void Purchase(string id);
}
