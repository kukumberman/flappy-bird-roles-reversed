using System;
using Core;
using Game.Core;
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
        public string FreeRewardDescriptionDefault;
        public string FreeRewardDescriptionSupporterPack;
        public string FreeRewardDescriptionAwait;
    }

    public Localization I18N;

    public PremiumStoreItemModel[] ItemModels;

    public bool HasSupporterPack;
    public bool FreeRewardAvailable;
    public string FreeRewardText;
    public string FreeRewardCountdownTimeText;
}

public sealed class PremiumStoreHudView : BaseHudWithModel<PremiumStoreHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<string> OnItemPurchaseButtonClicked;
    public event Action<string> DebugOnItemPurchaseButtonClicked;
    public event Action OnFreeRewardButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Text _txtCountdownTimer;

    [SerializeField]
    private Text _txtFreeReward;

    [SerializeField]
    private Button _btnFreeRewardDefault,
        _btnFreeRewardSupporterPack;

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

    [SerializeField]
    private Text _txtFreeRewardDescription;

    [Header("Extra")]
    [SerializeField]
    private Transform _socketFloatingTextOrigin;

    public Transform SocketFloatingTextOrigin => _socketFloatingTextOrigin;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _btnFreeRewardDefault.onClick.AddListener(ButtonFreeRewardClickHandler);
        _btnFreeRewardSupporterPack.onClick.AddListener(ButtonFreeRewardClickHandler);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _btnFreeRewardDefault.onClick.RemoveListener(ButtonFreeRewardClickHandler);
        _btnFreeRewardSupporterPack.onClick.RemoveListener(ButtonFreeRewardClickHandler);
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

        _txtFreeReward.text = model.FreeRewardText;
    }

    protected override void OnModelChanged(PremiumStoreHudModel model)
    {
        _btnFreeRewardDefault.gameObject.SetActive(
            model.FreeRewardAvailable && !model.HasSupporterPack
        );
        _btnFreeRewardSupporterPack.gameObject.SetActive(
            model.FreeRewardAvailable && model.HasSupporterPack
        );
        _txtFreeReward.gameObject.SetActive(model.FreeRewardAvailable);

        _txtCountdownTimer.gameObject.SetActive(!model.FreeRewardAvailable);
        _txtCountdownTimer.text = model.FreeRewardCountdownTimeText;

        UpdateLocalizedText();
    }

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

    private void ButtonFreeRewardClickHandler()
    {
        OnFreeRewardButtonClicked.SafeInvoke();
    }

    private void Item_OnPurchaseButtonClicked(string id)
    {
        if (Debug.isDebugBuild && Input.touchCount == 2)
        {
            if (new Rect(0, 0, 100, 100).Contains(Input.GetTouch(0).position))
            {
                DebugOnItemPurchaseButtonClicked.SafeInvoke(id);
                return;
            }
        }

        OnItemPurchaseButtonClicked.SafeInvoke(id);
    }

    private void UpdateLocalizedText()
    {
        _txtTitle.text = Model.I18N.Title;

        _txtFreeRewardDescription.text = Model.FreeRewardAvailable
            ? (
                Model.HasSupporterPack
                    ? Model.I18N.FreeRewardDescriptionSupporterPack
                    : Model.I18N.FreeRewardDescriptionDefault
            )
            : Model.I18N.FreeRewardDescriptionAwait;
    }
}

public sealed class PremiumStoreHudMediator : Mediator<PremiumStoreHudView>
{
    private const string kCurrencyRewardFormat =
        "+{0}<voffset=0.15em><size=0.5em>{1}</size></voffset>";

    private const string kRewardedVideoCustomId = "free_reward";

    // Dima: value is overriden from config
    private readonly CurrencyItem CurrencyFreeReward = new CurrencyItem()
    {
        Amount = 50,
        Type = CurrencyType.Coins
    };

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

    [Inject]
    private Timer _timer;

    [Inject]
    private DailyBonusManager _dailyBonusManager;

    [Inject]
    private IAdvertisementManager _advertisementManager;

    [Inject]
    private AdblockManager _adblockManager;

    [Inject]
    private GameConfigScriptableObject _gameConfig;

    [Inject]
    private LevelView _levelView;

    private PremiumStoreHudModel _viewModel;

    protected override void Show()
    {
        var props = _gameConfig.GameSettings.FreeReward;
        CurrencyFreeReward.Amount = props.Currency.Amount;
        CurrencyFreeReward.Type = props.Currency.Type;

        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnItemPurchaseButtonClicked += View_OnItemPurchaseButtonClicked;
        _view.OnFreeRewardButtonClicked += View_OnFreeRewardButtonClicked;
        _view.DebugOnItemPurchaseButtonClicked += View_DebugOnItemPurchaseButtonClicked;

        _inAppPurchasingManager.OnPurchaseSucceeded += InAppPurchasingManager_OnPurchaseSucceeded;
        _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;

        _viewModel = new PremiumStoreHudModel
        {
            I18N = new PremiumStoreHudModel.Localization(),
            ItemModels = new PremiumStoreItemModel[CurrencyManager.PremiumItemIds.Length],
            FreeRewardText = string.Format(
                kCurrencyRewardFormat,
                CurrencyFreeReward.Amount,
                CurrencyManager.PrettyCurrencyAsSprite(CurrencyFreeReward.Type)
            ),
            FreeRewardAvailable = IsFreeRewardAvailable(),
            FreeRewardCountdownTimeText = PrettyTime(),
            HasSupporterPack = _adblockManager.HasAdblocker,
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
        _view.OnItemPurchaseButtonClicked -= View_OnItemPurchaseButtonClicked;
        _view.OnFreeRewardButtonClicked -= View_OnFreeRewardButtonClicked;
        _view.DebugOnItemPurchaseButtonClicked -= View_DebugOnItemPurchaseButtonClicked;

        _inAppPurchasingManager.OnPurchaseSucceeded -= InAppPurchasingManager_OnPurchaseSucceeded;
        _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnItemPurchaseButtonClicked(string id)
    {
        _inAppPurchasingManager.Purchase(id);
    }

    private void View_DebugOnItemPurchaseButtonClicked(string id)
    {
        InAppPurchasingManager_OnPurchaseSucceeded(id);
    }

    private void View_OnFreeRewardButtonClicked()
    {
        if (_adblockManager.HasAdblocker)
        {
            ClaimReward();
            return;
        }

        if (_advertisementManager.CanShowRewardedAdv())
        {
            _advertisementManager.ShowRewardedAd(kRewardedVideoCustomId, () => ClaimReward());
        }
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

                CreateCurrencyFloatingText((int)payout.quantity, currencyType);
            }
        }
    }

    private void Timer_ONE_SECOND_TICK()
    {
        _viewModel.FreeRewardCountdownTimeText = PrettyTime();
        _viewModel.FreeRewardAvailable = IsFreeRewardAvailable();
        _viewModel.SetChanged();
    }

    private bool IsFreeRewardAvailable()
    {
        return _dailyBonusManager.IsFreeRewardAvailable();
    }

    private string PrettyTime()
    {
        var seconds = _dailyBonusManager.FreeRewardEnergySystem.SecondsToNextClaim;
        var str = EnergySystem.FormatSecondsToHoursMinutesSeconds(seconds);
        return str;
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Title = _localizationManager.GetValue("premium_store_title");
        _viewModel.I18N.FreeRewardDescriptionDefault = _localizationManager.GetValue(
            "premium_store-free_reward-default"
        );
        _viewModel.I18N.FreeRewardDescriptionSupporterPack = _localizationManager.GetValue(
            "premium_store-free_reward-supporter_pack"
        );
        _viewModel.I18N.FreeRewardDescriptionAwait = _localizationManager.GetValue(
            "premium_store-free_reward-await"
        );
    }

    private void ClaimReward()
    {
        var currency = _currencyManager.MainWallet.GetCurrency(CurrencyFreeReward.Type);
        currency.Amount += CurrencyFreeReward.Amount;

        _dailyBonusManager.FreeRewardEnergySystem.ConsumeNow(1);

        _currencyManager.Save();

        _viewModel.FreeRewardCountdownTimeText = PrettyTime();
        _viewModel.FreeRewardAvailable = IsFreeRewardAvailable();
        _viewModel.SetChanged();

        _levelView.AudioCoin.PlayRandomSound();

        CreateCurrencyFloatingText(CurrencyFreeReward.Amount, CurrencyFreeReward.Type);
    }

    private void CreateCurrencyFloatingText(int amount, CurrencyType type)
    {
        var parent = Context.Current.Get<Game.UI.GameView>().Canvas.transform;
        var position = _view.SocketFloatingTextOrigin.position;
        var floatingText = UnityEngine.Object.Instantiate(
            _levelView.PrefabFloatingTextUI,
            position,
            Quaternion.identity,
            parent
        );
        floatingText.UpdateVisual(amount, CurrencyManager.PrettyCurrencyAsSprite(type));
        floatingText.AnimateAndForget();
    }
}
