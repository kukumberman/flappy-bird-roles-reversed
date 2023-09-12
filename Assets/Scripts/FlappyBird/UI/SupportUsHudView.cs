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
    public sealed class Localization
    {
        public string Title;
        public string[] Descriptions;
    }

    public string PriceText;
    public Localization I18N;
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
    private PopupHudViewAnimated _popupAnimated;

    [Header("Localization")]
    [SerializeField]
    private Text _txtTitle;

    [SerializeField]
    private Text[] _txtDescriptions;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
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

        UpdateLocalizedText();
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void ButtonPurchaseClickHandler()
    {
        OnPurchaseButtonClicked.SafeInvoke();
    }

    private void UpdateLocalizedText()
    {
        _txtTitle.text = Model.I18N.Title;

        for (int i = 0; i < _txtDescriptions.Length; i++)
        {
            _txtDescriptions[i].text = Model.I18N.Descriptions[i];
        }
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

    [Inject]
    private LocalizationManager _localizationManager;

    private SupportUsModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnPurchaseButtonClicked += View_OnPurchaseButtonClicked;
        _inAppPurchasingManager.OnPurchaseSucceeded += InAppPurchasingManager_OnPurchaseSucceeded;

        _viewModel = new SupportUsModel
        {
            PriceText = "300 bux",
            I18N = new SupportUsModel.Localization(),
        };
        _viewModel.PriceText = GetPriceText();

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnPurchaseButtonClicked -= View_OnPurchaseButtonClicked;
        _inAppPurchasingManager.OnPurchaseSucceeded -= InAppPurchasingManager_OnPurchaseSucceeded;
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Title = _localizationManager.GetValue("supporter_title");
        _viewModel.I18N.Descriptions = new string[]
        {
            _localizationManager.GetValue("supporter_text_0"),
            _localizationManager.GetValue("supporter_text_1"),
            _localizationManager.GetValue("supporter_text_2"),
        };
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
