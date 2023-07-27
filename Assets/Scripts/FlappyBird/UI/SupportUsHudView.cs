using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using Project;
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

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);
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
    private const string ADBLOCK_PRODUCT_ID = "adblock";

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private AdblockManager _adblockManager;

    [Inject]
    private IInAppPurchasingManager _inAppPurchasingManager;

    private SupportUsModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnPurchaseButtonClicked += View_OnPurchaseButtonClicked;
        _inAppPurchasingManager.OnPurchaseSucceeded += InAppPurchasingManager_OnPurchaseSucceeded;

        _viewModel = new SupportUsModel { PriceText = "300 bux", };

        if (_inAppPurchasingManager.TryGetProductPrice(ADBLOCK_PRODUCT_ID, out string price))
        {
            _viewModel.PriceText = price;
        }

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnPurchaseButtonClicked -= View_OnPurchaseButtonClicked;
        _inAppPurchasingManager.OnPurchaseSucceeded -= InAppPurchasingManager_OnPurchaseSucceeded;
    }

    private void View_OnCloseButtonClicked()
    {
        HideSelf();
    }

    private void View_OnPurchaseButtonClicked()
    {
        // Dima: display loading screen?
        _inAppPurchasingManager.Purchase(ADBLOCK_PRODUCT_ID);
    }

    private void HideSelf()
    {
        _hudManager.HideAdditional<SupportUsHudMediator>();
    }

    private void InAppPurchasingManager_OnPurchaseSucceeded(string id)
    {
        if (id == ADBLOCK_PRODUCT_ID)
        {
            HideSelf();
            _adblockManager.PurchasedSuccessfully();
        }
    }
}
