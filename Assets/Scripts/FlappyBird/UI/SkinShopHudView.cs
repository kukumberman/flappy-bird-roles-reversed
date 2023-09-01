using System;
using System.Collections.Generic;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class SkinShopHudModel : Observable
{
    public int Coins;
    public SkinShopCollectionModel CollectionModel;
}

public sealed class SkinShopHudView : BaseHudWithModel<SkinShopHudModel>
{
    public event Action OnCloseButtonClicked;
    public event Action<SkinSlotType> OnSkinCategoryButtonClicked;
    public event Action<string> OnSkinMainButtonClicked;
    public event Action<string> OnSkinPurchaseButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private Text _txtCoins;

    [SerializeField]
    private SkinShopCategoryButtonView[] _slotsButtons;

    [SerializeField]
    private SkinShopCollectionView _collectionView;

    [SerializeField]
    private DraggableImageSkinPreview _draggablePreview;

    private Transform _previewTarget;

    private void Awake()
    {
        // test
        _previewTarget = GameObject.Find("Skin Preview/Root").transform;
        _draggablePreview.SetTarget(_previewTarget);
    }

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        _collectionView.OnSkinMainButtonClicked += CollectionView_OnSkinMainButtonClicked;
        _collectionView.OnSkinPurchaseButtonClicked += CollectionView_OnSkinPurchaseButtonClicked;

        for (int i = 0; i < _slotsButtons.Length; i++)
        {
            _slotsButtons[i].OnButtonClicked += SkinShopHudView_OnButtonClicked;
        }
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        _collectionView.OnSkinMainButtonClicked -= CollectionView_OnSkinMainButtonClicked;
        _collectionView.OnSkinPurchaseButtonClicked -= CollectionView_OnSkinPurchaseButtonClicked;

        for (int i = 0; i < _slotsButtons.Length; i++)
        {
            _slotsButtons[i].OnButtonClicked -= SkinShopHudView_OnButtonClicked;
        }
    }

    protected override void OnApplyModel(SkinShopHudModel model)
    {
        _collectionView.Model = model.CollectionModel;
    }

    protected override void OnModelChanged(SkinShopHudModel model)
    {
        _txtCoins.text = $"{model.Coins}";
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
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
}

public sealed class SkinShopHudMediator : Mediator<SkinShopHudView>
{
    public event Action OnClose;

    [Inject]
    private CurrencyManager _currencyManager;

    [Inject]
    private SkinManager _skinManager;

    private SkinShopHudModel _viewModel;

    private SkinSlotType _selectedSlotType;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        _view.OnSkinCategoryButtonClicked += View_OnSkinCategoryButtonClicked;
        _view.OnSkinMainButtonClicked += View_OnSkinMainButtonClicked;
        _view.OnSkinPurchaseButtonClicked += View_OnSkinPurchaseButtonClicked;

        _currencyManager.OnTotalCoinsChanged += CurrencyManager_OnTotalCoinsChanged;

        _viewModel = new SkinShopHudModel()
        {
            Coins = _currencyManager.TotalCoins,
            CollectionModel = new SkinShopCollectionModel()
            {
                Items = new List<SkinShopCollectionItemModel>(),
            },
        };

        PopulateCollectionModel();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        _view.OnSkinCategoryButtonClicked -= View_OnSkinCategoryButtonClicked;
        _view.OnSkinMainButtonClicked -= View_OnSkinMainButtonClicked;
        _view.OnSkinPurchaseButtonClicked -= View_OnSkinPurchaseButtonClicked;

        _currencyManager.OnTotalCoinsChanged -= CurrencyManager_OnTotalCoinsChanged;
    }

    private void PopulateCollectionModel()
    {
        _viewModel.CollectionModel.Items.Clear();

        var skins = _skinManager.GetSkinsBySlot(_selectedSlotType);

        for (int i = 0, length = skins.Count; i < length; i++)
        {
            var skinModel = new SkinShopCollectionItemModel
            {
                Id = skins[i].Id,
                Price = skins[i].Price,
                IsUnlocked = _skinManager.IsSkinUnlocked(skins[i].Id),
                IsEnoughMoney = _currencyManager.TotalCoins >= skins[i].Price,
                Sprite = null, // todo
            };

            _viewModel.CollectionModel.Items.Add(skinModel);
        }
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnSkinCategoryButtonClicked(SkinSlotType slotType)
    {
        _selectedSlotType = slotType;

        PopulateCollectionModel();

        _viewModel.CollectionModel.SetChanged();
    }

    private void View_OnSkinMainButtonClicked(string id)
    {
        throw new NotImplementedException();
    }

    private void View_OnSkinPurchaseButtonClicked(string id)
    {
        if (_skinManager.TryPurchaseSkin(id))
        {
            _skinManager.Save();

            var skinModel = _viewModel.CollectionModel.Items.Find(model => model.Id == id);

            if (skinModel != null)
            {
                skinModel.IsUnlocked = true;
                skinModel.SetChanged();
            }
        }
    }

    private void CurrencyManager_OnTotalCoinsChanged()
    {
        _viewModel.Coins = _currencyManager.TotalCoins;
        _viewModel.SetChanged();
    }
}
