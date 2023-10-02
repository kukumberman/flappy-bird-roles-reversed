using System;
using System.Linq;
using UnityEngine;
#if UNITY_ANDROID || UNITY_IOS
using Unity.Services.Core;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif

#if UNITY_ANDROID || UNITY_IOS
public sealed class UnityInAppPurchasingManager : IDetailedStoreListener, IInAppPurchasingManager
{
    public event Action OnInitializedEvent;
    public event Action<string> OnPurchaseSucceeded;
    public event Action<string> OnPurchaseFailedEvent;

    private IStoreController _storeController;
    private IExtensionProvider _extensionProvider;

    public bool IsInitialized { get; private set; }

    public async void Initialize()
    {
        var options = new InitializationOptions();
        options.SetOption("com.unity.services.core.environment-name", GetEnvironemtName());

        await UnityServices.InitializeAsync(options);

        var builder = ConfigurationBuilder.Instance(
            StandardPurchasingModule.Instance(GetAppStoreType())
        );

        var catalog = Resources.Load<TextAsset>("IAPProductCatalog");
        var productCatalog = JsonUtility.FromJson<ProductCatalog>(catalog.text);

        foreach (var item in productCatalog.allProducts)
        {
            builder.AddProduct(item.id, item.type);
        }

        UnityPurchasing.Initialize(this, builder);
    }

    public bool TryGetProductPrice(string id, out string price)
    {
        price = "";

        var product = GetProduct(id);

        if (product == null)
        {
            return false;
        }

        price = product.metadata.localizedPriceString;

        return true;
    }

    public void Purchase(string id)
    {
        _storeController.InitiatePurchase(id);
    }

    public bool IsProductAlreadyPurchased(string id)
    {
        var product = GetProduct(id);

        if (product == null)
        {
            return false;
        }

        return product.hasReceipt;
    }

    private Product GetProduct(string id)
    {
        return _storeController.products.all.FirstOrDefault(p => p.definition.id == id);
    }

    private string GetEnvironemtName()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        return "test";
#else
        return "production";
#endif
    }

    private AppStore GetAppStoreType()
    {
#if UNITY_ANDROID
        return AppStore.GooglePlay;
#elif UNITY_IOS
        return AppStore.AppleAppStore;
#else
        return AppStore.NotSpecified;
#endif
    }

    #region IDetailedStoreListener
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("UnityInAppPurchasingManager.OnInitialized");

        _storeController = controller;
        _extensionProvider = extensions;

        IsInitialized = true;
        OnInitializedEvent.SafeInvoke();
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"UnityInAppPurchasingManager.OnInitializeFailed: {error}");
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"UnityInAppPurchasingManager.OnInitializeFailed: {error} - {message}");
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        OnPurchaseFailedEvent.SafeInvoke(product.definition.id);

        Debug.LogError(
            $"UnityInAppPurchasingManager.OnPurchaseFailed: {product.definition.id} - {failureReason}"
        );
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        OnPurchaseFailedEvent.SafeInvoke(product.definition.id);

        Debug.LogError(
            $"UnityInAppPurchasingManager.OnPurchaseFailed: {product.definition.id} - {failureDescription}"
        );
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        Debug.Log(
            $"UnityInAppPurchasingManager.ProcessPurchase: {purchaseEvent.purchasedProduct.definition.id}"
        );

        var id = purchaseEvent.purchasedProduct.definition.id;
        OnPurchaseSucceeded.SafeInvoke(id);
        return PurchaseProcessingResult.Complete;
    }
    #endregion
}
#endif
