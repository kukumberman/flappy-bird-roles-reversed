using System;
using System.Collections.Generic;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using Project;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions.CasualGame;
using Text = TMPro.TextMeshProUGUI;

public sealed class SkinShopHudModel : Observable
{
    public sealed class Localization
    {
        public string SkinPreviewAutoRotate;
    }

    public CurrencyWallet Wallet;
    public bool AutoRotate;
    public SkinSlotType SelectSkinSlotType;
    public SkinShopCollectionModel CollectionModel;
    public Localization I18N;
}

public sealed class SkinShopHudView : BaseHudWithModel<SkinShopHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action OnAddCurrencyButtonClicked;
    public event Action<bool> OnToggleAutoRotateChanged;
    public event Action<SkinSlotType> OnSkinCategoryButtonClicked;
    public event Action<string> OnSkinMainButtonClicked;
    public event Action<string> OnSkinPurchaseButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Button _btnAddCurrency;

    [SerializeField]
    private CurrencyCollectionView _currencyCollectionView;

    [SerializeField]
    private Toggle _toggleAutoRotate;

    [SerializeField]
    private Text _txtAutoRotate;

    [SerializeField]
    private SkinShopCategoryButtonView[] _slotsButtons;

    [SerializeField]
    private SkinShopCollectionView _collectionView;

    [SerializeField]
    private DraggableImageSkinPreview _draggablePreview;

    [SerializeField]
    private UIParticleSystem _particleSystemSkinSlot;

    private Material _materialParticleSlot;
    private Texture _defaultTextureUsedInMaterial;

    private Transform _previewTarget;

    public List<SkinSlotType> Slots { get; private set; } = new List<SkinSlotType>();

    private void Awake()
    {
        // test
        _previewTarget = GameObject.Find("Skin Preview/Root").transform;
        _draggablePreview.SetTarget(_previewTarget);

        for (int i = 0; i < _slotsButtons.Length; i++)
        {
            Slots.Add(_slotsButtons[i].SlotType);
        }
    }

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _btnAddCurrency.onClick.AddListener(ButtonAddCurrencyClickHandler);
        _toggleAutoRotate.onValueChanged.AddListener(ToggleAutoRotateValueChanged);
        _collectionView.OnSkinMainButtonClicked += CollectionView_OnSkinMainButtonClicked;
        _collectionView.OnSkinPurchaseButtonClicked += CollectionView_OnSkinPurchaseButtonClicked;

        for (int i = 0; i < _slotsButtons.Length; i++)
        {
            _slotsButtons[i].OnButtonClicked += SkinShopHudView_OnButtonClicked;
        }

        _materialParticleSlot = _particleSystemSkinSlot.material;
        _defaultTextureUsedInMaterial = _materialParticleSlot.mainTexture;
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _btnAddCurrency.onClick.RemoveListener(ButtonAddCurrencyClickHandler);
        _toggleAutoRotate.onValueChanged.RemoveListener(ToggleAutoRotateValueChanged);
        _collectionView.OnSkinMainButtonClicked -= CollectionView_OnSkinMainButtonClicked;
        _collectionView.OnSkinPurchaseButtonClicked -= CollectionView_OnSkinPurchaseButtonClicked;

        for (int i = 0; i < _slotsButtons.Length; i++)
        {
            _slotsButtons[i].OnButtonClicked -= SkinShopHudView_OnButtonClicked;
        }

        // Dima: avoid asset changes
        _materialParticleSlot.mainTexture = _defaultTextureUsedInMaterial;
    }

    protected override void OnApplyModel(SkinShopHudModel model)
    {
        _currencyCollectionView.Setup(model.Wallet);

        _collectionView.Model = model.CollectionModel;

        UpdateLocalizedText();
    }

    protected override void OnModelChanged(SkinShopHudModel model)
    {
        _toggleAutoRotate.SetIsOnWithoutNotify(model.AutoRotate);

        _draggablePreview.AutoRotate = model.AutoRotate;

        var particleTexture = GetSlotSprite(model.SelectSkinSlotType).texture;
        _materialParticleSlot.mainTexture = particleTexture;
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    private void ButtonAddCurrencyClickHandler()
    {
        OnAddCurrencyButtonClicked.SafeInvoke();
    }

    private void ToggleAutoRotateValueChanged(bool isOn)
    {
        OnToggleAutoRotateChanged.SafeInvoke(isOn);
    }

    private void SkinShopHudView_OnButtonClicked(SkinSlotType slotType)
    {
        OnSkinCategoryButtonClicked.SafeInvoke(slotType);
    }

    private void CollectionView_OnSkinMainButtonClicked(string id)
    {
        OnSkinMainButtonClicked.SafeInvoke(id);
    }

    private void CollectionView_OnSkinPurchaseButtonClicked(string id)
    {
        OnSkinPurchaseButtonClicked.SafeInvoke(id);
    }

    private void UpdateLocalizedText()
    {
        _txtAutoRotate.text = Model.I18N.SkinPreviewAutoRotate;
    }

    private Sprite GetSlotSprite(SkinSlotType type)
    {
        for (int i = 0; i < _slotsButtons.Length; i++)
        {
            if (_slotsButtons[i].SlotType == type)
            {
                return _slotsButtons[i].SlotSprite;
            }
        }

        return null;
    }
}

public sealed class SkinShopHudMediator : Mediator<SkinShopHudView>
{
    public event Action OnClose;

    [Inject]
    private CurrencyManager _currencyManager;

    [Inject]
    private SkinManager _skinManager;

    [Inject]
    private LevelView _levelView;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private LocalizationManager _localizationManager;

    [Inject]
    private HudManager _hudManager;

    [Inject]
    private AudioClipStorage _audioStorage;

    [Inject]
    private AudioManager _audioManager;

    [Inject]
    private AirplaneManager _airplaneManager;

    private SkinShopHudModel _viewModel;

    private SkinSlotType _selectedSlotType;

    private SkinShopConfirmPopupHudMediator _confirmHud;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnAddCurrencyButtonClicked += View_OnAddCurrencyButtonClicked;
        _view.OnToggleAutoRotateChanged += View_OnToggleAutoRotateChanged;
        _view.OnSkinCategoryButtonClicked += View_OnSkinCategoryButtonClicked;
        _view.OnSkinMainButtonClicked += View_OnSkinMainButtonClicked;
        _view.OnSkinPurchaseButtonClicked += View_OnSkinPurchaseButtonClicked;

        _selectedSlotType = _view.Slots[0];

        _viewModel = new SkinShopHudModel()
        {
            Wallet = _currencyManager.MainWallet,
            AutoRotate = _gameModel.SkinPreviewAutoRotate,
            SelectSkinSlotType = _selectedSlotType,
            CollectionModel = new SkinShopCollectionModel()
            {
                Items = new List<SkinShopCollectionItemModel>(),
            },
            I18N = new SkinShopHudModel.Localization(),
        };

        PopulateLocalizedText();

        PopulateCollectionModel();

        ResetSkinPreview();

        _view.Model = _viewModel;

        _levelView.AudioBirdSwing.IsActive = false;
        _airplaneManager.IsAudioActive = false;
    }

    protected override void Hide()
    {
        _levelView.AudioBirdSwing.IsActive = true;
        _airplaneManager.IsAudioActive = true;

        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnAddCurrencyButtonClicked -= View_OnAddCurrencyButtonClicked;
        _view.OnToggleAutoRotateChanged -= View_OnToggleAutoRotateChanged;
        _view.OnSkinCategoryButtonClicked -= View_OnSkinCategoryButtonClicked;
        _view.OnSkinMainButtonClicked -= View_OnSkinMainButtonClicked;
        _view.OnSkinPurchaseButtonClicked -= View_OnSkinPurchaseButtonClicked;

        // Dima: ok to apply here?
        _skinManager.ApplySkin(_levelView.GameplayPreview);
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.SkinPreviewAutoRotate = _localizationManager.GetValue(
            "skinshop_autorotate"
        );
    }

    private void PopulateCollectionModel()
    {
        _viewModel.CollectionModel.Items.Clear();

        _viewModel.CollectionModel.Items.Add(
            new SkinShopCollectionItemModel() { Id = null, IsUnlocked = true }
        );

        var skins = _skinManager.GetSkinsBySlot(_selectedSlotType);

        for (int i = 0, length = skins.Count; i < length; i++)
        {
            var skin = skins[i];

            var skinModel = new SkinShopCollectionItemModel
            {
                Id = skin.Id,
                PriceAmount = skin.Price.Amount,
                PriceType = skin.Price.Type,
                IsUnlocked = _skinManager.IsSkinUnlocked(skin.Id),
                IsEnoughMoney = EnoughMoney(skin),
                Sprite = skin.Sprite,
                IsSelected = false,
            };

            _viewModel.CollectionModel.Items.Add(skinModel);
        }

        UpdateSkinsSelectedState();
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnAddCurrencyButtonClicked()
    {
        var hud = _hudManager.ShowAdditional<PremiumStoreHudMediator>();
        hud.OnClose += () =>
        {
            _hudManager.HideAdditional<PremiumStoreHudMediator>();
        };
    }

    private void View_OnToggleAutoRotateChanged(bool isOn)
    {
        _viewModel.AutoRotate = isOn;
        _viewModel.SetChanged();

        _gameModel.SkinPreviewAutoRotate = isOn;
        _gameModel.Save();
    }

    private void View_OnSkinCategoryButtonClicked(SkinSlotType slotType)
    {
        _selectedSlotType = slotType;

        PopulateCollectionModel();

        _viewModel.CollectionModel.SetChanged();

        ResetSkinPreview();

        _viewModel.SelectSkinSlotType = _selectedSlotType;
        _viewModel.SetChanged();
    }

    private void View_OnSkinMainButtonClicked(string id)
    {
        if (_skinManager.IsSkinUnlocked(id) || id == null)
        {
            _skinManager.SetSelectedSkin(id, _selectedSlotType);
            _skinManager.Save();
        }
        var skin = _skinManager.GetSkinById(id);
        _levelView.ShopPreview.ApplySkin(skin, _selectedSlotType);
        _levelView.AudioSkinEquip.PlayRandomSound();

        UpdateSkinsSelectedState();
    }

    private void View_OnSkinPurchaseButtonClicked(string id)
    {
        var skin = _skinManager.GetSkinById(id);

        if (skin == null)
        {
            return;
        }

        if (!EnoughMoney(skin))
        {
            var clip = _audioStorage.Get("skin_shop_not_enough_money");
            _audioManager.PlayOneShot(clip);
        }

        _confirmHud = new SkinShopConfirmPopupHudMediator(skin);
        _hudManager.ShowAdditional(_confirmHud);

        _confirmHud.OnConfirmed += ConfirmHud_OnConfirmed;
        _confirmHud.OnClose += ConfirmHud_OnClose;
        _confirmHud.OnRequestPremium += ConfirmHud_OnRequestPremium;
    }

    private void ConfirmHud_OnRequestPremium()
    {
        View_OnAddCurrencyButtonClicked();
    }

    private void ConfirmHud_OnConfirmed(bool confirmed)
    {
        if (confirmed)
        {
            ProcessPurchase(_confirmHud.SkinId);
        }
    }

    private void ConfirmHud_OnClose()
    {
        _confirmHud.OnConfirmed -= ConfirmHud_OnConfirmed;
        _confirmHud.OnClose -= ConfirmHud_OnClose;
        _confirmHud.OnRequestPremium -= ConfirmHud_OnRequestPremium;
        _confirmHud = null;

        _hudManager.HideAdditional<SkinShopConfirmPopupHudMediator>();
    }

    private void ProcessPurchase(string id)
    {
        if (_skinManager.TryPurchaseSkin(id))
        {
            _skinManager.Save();

            var clip = _audioStorage.Get("skin_shop_skin_purchased");
            _audioManager.PlayOneShot(clip);

            var skinModel = _viewModel.CollectionModel.Items.Find(model => model.Id == id);

            if (skinModel != null)
            {
                skinModel.IsUnlocked = true;
                skinModel.SetChanged();
            }

            View_OnSkinMainButtonClicked(id);
        }
    }

    private void ResetSkinPreview()
    {
        _skinManager.ApplySkin(_levelView.ShopPreview);
    }

    private bool EnoughMoney(SkinScriptableObject skin)
    {
        return _currencyManager.GetCurrency(skin.Price.Type).Amount >= skin.Price.Amount;
    }

    private void UpdateSkinsSelectedState()
    {
        var selectedSkinInCategory = _skinManager.GetSelectedSkin(_selectedSlotType);
        var skinId = selectedSkinInCategory != null ? selectedSkinInCategory.Id : null;

        var length = _viewModel.CollectionModel.Items.Count;

        for (int i = 0; i < length; i++)
        {
            var item = _viewModel.CollectionModel.Items[i];
            item.IsSelected = skinId == item.Id;
            item.SetChanged();
        }
    }
}
