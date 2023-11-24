using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class PremiumStoreHudModel : Observable
{
    public sealed class Localization
    {
        public string Title;
    }

    public Localization I18N;

    public PremiumStoreItemModel[] ItemModels;
}

public sealed class PremiumStoreHudView : BaseHudWithModel<PremiumStoreHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<string> OnItemPurcaseButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private PopupHudViewAnimated _popupAnimated;

    [Header("Collection")]
    [SerializeField]
    private PremiumStoreItemView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    [Header("Localization")]
    [SerializeField]
    private Text _txtTitle;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
    }

    protected override void OnApplyModel(PremiumStoreHudModel model)
    {
        UpdateLocalizedText();

        _contentParent.DestroyChildrens();

        for (int i = 0; i < model.ItemModels.Length; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            item.Model = model.ItemModels[i];
            item.OnPurchaseButtonClicked += Item_OnPurchaseButtonClicked;
        }
    }

    protected override void OnModelChanged(PremiumStoreHudModel model) { }

    private void ButtonCloseClickHandler()
    {
        if (_popupAnimated != null)
        {
            _popupAnimated.DoHideAnimation(OnCloseButtonClicked);
        }
        else
        {
            OnCloseButtonClicked.SafeInvoke();
        }
    }

    private void Item_OnPurchaseButtonClicked(string id)
    {
        OnItemPurcaseButtonClicked.SafeInvoke(id);
    }

    private void UpdateLocalizedText()
    {
        _txtTitle.text = Model.I18N.Title;
    }
}

public sealed class PremiumStoreHudMediator : Mediator<PremiumStoreHudView>
{
    public event Action OnClose;

    [Inject]
    private LocalizationManager _localizationManager;

    [Inject]
    private IInAppPurchasingManager _inAppPurchasingManager;

    [Inject]
    private SpriteStorage _spriteStorage;

    [Inject]
    private CurrencyManager _currencyManager;

    [Inject]
    private AudioClipStorage _audioStorage;

    [Inject]
    private AudioManager _audioManager;

    private PremiumStoreHudModel _viewModel;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnItemPurcaseButtonClicked += View_OnItemPurcaseButtonClicked;

        _inAppPurchasingManager.OnPurchaseSucceeded += InAppPurchasingManager_OnPurchaseSucceeded;

        _viewModel = new PremiumStoreHudModel
        {
            I18N = new PremiumStoreHudModel.Localization(),
            ItemModels = new PremiumStoreItemModel[CurrencyManager.PremiumItemIds.Length],
        };

        for (int i = 0; i < _viewModel.ItemModels.Length; i++)
        {
            var id = CurrencyManager.PremiumItemIds[i];

            var product = _inAppPurchasingManager.GetProduct(id);

            if (product == null)
            {
                continue;
            }

            if (
                !Enum.TryParse<CurrencyType>(
                    product.definition.payout.subtype,
                    out var currencyType
                )
            )
            {
                continue;
            }

            var itemModel = new PremiumStoreItemModel
            {
                Id = id,
                CurrencyType = currencyType,
                Sprite = _spriteStorage.Get(id),
                BackgroundSprite = _spriteStorage.Get($"premium_button_{currencyType}"),
                PriceText = product.metadata.localizedPriceString,
                RewardText = $"{product.definition.payout.quantity}"
            };

            _viewModel.ItemModels[i] = itemModel;
        }

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnItemPurcaseButtonClicked -= View_OnItemPurcaseButtonClicked;

        _inAppPurchasingManager.OnPurchaseSucceeded -= InAppPurchasingManager_OnPurchaseSucceeded;
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnItemPurcaseButtonClicked(string id)
    {
        _inAppPurchasingManager.Purchase(id);
    }

    private void InAppPurchasingManager_OnPurchaseSucceeded(string id)
    {
        var idx = Array.IndexOf(CurrencyManager.PremiumItemIds, id);
        if (idx != -1)
        {
            var product = _inAppPurchasingManager.GetProduct(id);

            if (product == null)
            {
                Debug.LogWarning("this should never happen");
                return;
            }

            var payout = product.definition.payout;

            if (Enum.TryParse<CurrencyType>(payout.subtype, out var currencyType))
            {
                var currencyItem = _currencyManager.GetCurrency(currencyType);
                currencyItem.Amount += (int)payout.quantity;
                _currencyManager.Save();

                var clip = _audioStorage.Get("premium_store_purchased");
                _audioManager.PlayOneShot(clip);
            }
        }
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Title = _localizationManager.GetValue("premium_store_title");
    }
}
