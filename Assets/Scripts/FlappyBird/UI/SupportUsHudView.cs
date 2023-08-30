using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using Project.Config;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class SupportUsModel : Observable
{
    public string PriceText;
}

public sealed class SupportUsHudView : BaseHudWithModel<SupportUsModel>
{
    public event Action OnCloseButtonClicked;
    public event Action OnPurchaseButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Button _btnPurchase;

    [SerializeField]
    private Text _txtPrice;

    [SerializeField]
    private SupportUsHudViewAnimated _viewAnimated;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);

        if (_viewAnimated != null)
        {
            _viewAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _btnPurchase.onClick.RemoveListener(ButtonPurchaseClickHandler);
    }

    protected override void OnModelChanged(SupportUsModel model)
    {
        _txtPrice.text = model.PriceText;
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void ButtonPurchaseClickHandler()
    {
        OnPurchaseButtonClicked.SafeInvoke();
    }
}

public sealed class SupportUsHudMediator : Mediator<SupportUsHudView>
{
    [Inject]
    private HudManager _hudManager;

    [Inject]
    private AdblockManager _adblockManager;

    [Inject]
    private IInAppPurchasingManager _inAppPurchasingManager;

    [Inject]
    private ProjectGameConfig _gameConfig;

    private SupportUsModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnPurchaseButtonClicked += View_OnPurchaseButtonClicked;
        _inAppPurchasingManager.OnPurchaseSucceeded += InAppPurchasingManager_OnPurchaseSucceeded;

        _viewModel = new SupportUsModel { PriceText = "300 bux", };
        _viewModel.PriceText = GetPriceText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnPurchaseButtonClicked -= View_OnPurchaseButtonClicked;
        _inAppPurchasingManager.OnPurchaseSucceeded -= InAppPurchasingManager_OnPurchaseSucceeded;
    }

    private string GetPriceText()
    {
        if (_gameConfig.GameSettings.UI.OverrideSupporterPackPriceText)
        {
            return _gameConfig.GameSettings.UI.SupporterPackPriceText;
        }

        if (
            _inAppPurchasingManager.TryGetProductPrice(
                AdblockManager.ADBLOCK_PRODUCT_ID,
                out string price
            )
        )
        {
            return price;
        }

        return "unknown price";
    }

    private void View_OnCloseButtonClicked()
    {
        HideSelf();
    }

    private void View_OnPurchaseButtonClicked()
    {
        // Dima: display loading screen?
        _inAppPurchasingManager.Purchase(AdblockManager.ADBLOCK_PRODUCT_ID);
    }

    private void HideSelf()
    {
        _hudManager.HideAdditional<SupportUsHudMediator>();
    }

    private void InAppPurchasingManager_OnPurchaseSucceeded(string id)
    {
        if (id == AdblockManager.ADBLOCK_PRODUCT_ID)
        {
            HideSelf();
            _adblockManager.PurchasedSuccessfully();
        }
    }
}
