using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class SkinShopCollectionItemModel : Observable
{
    public string Id;
    public int PriceAmount;
    public CurrencyType PriceType;
    public bool IsUnlocked;
    public bool IsEnoughMoney;
    public Sprite Sprite;
    public bool IsSelected;
}

public sealed class SkinShopCollectionItemView : BehaviourWithModel<SkinShopCollectionItemModel>
{
    [Serializable]
    private sealed class CurrencyColorItem
    {
        public CurrencyType Type;
        public Color Color;
    }

    public event Action<string> OnSkinMainButtonClicked;
    public event Action<string> OnSkinPurchaseButtonClicked;

    [SerializeField]
    private Image _img;

    [SerializeField]
    private Text _txtPrice;

    [SerializeField]
    private Text _txtId;

    [SerializeField]
    private Button _btnMain;

    [SerializeField]
    private Button _btnPurchase;

    [SerializeField]
    private Image _imgPurchase;

    [SerializeField]
    private GameObject _contentWhenSelected;

    [Header("Colors")]
    [SerializeField]
    private CurrencyColorItem[] _currencyColors;

    protected override void OnEnable()
    {
        _btnMain.onClick.AddListener(ButtonMainClickHandler);
        _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnMain.onClick.RemoveListener(ButtonMainClickHandler);
        _btnPurchase.onClick.RemoveListener(ButtonPurchaseClickHandler);
    }

    protected override void OnModelChanged(SkinShopCollectionItemModel model)
    {
        _contentWhenSelected.SetActive(model.IsUnlocked && model.IsSelected);

        if (model.Id == null)
        {
            DisplayAsEmpty();
            return;
        }

        if (_txtId != null)
        {
            _txtId.text = model.Id;
        }
        _txtPrice.text = CurrencyManager.PrettyString(model.PriceType, model.PriceAmount);
        _txtPrice.color = model.IsEnoughMoney ? Color.white : Color.red;
        _btnPurchase.gameObject.SetActive(!model.IsUnlocked);
        _img.sprite = model.Sprite;
        _imgPurchase.color = GetCurrencyColor(model.PriceType);
    }

    private void ButtonMainClickHandler()
    {
        OnSkinMainButtonClicked.SafeInvoke(Model.Id);
    }

    private void ButtonPurchaseClickHandler()
    {
        OnSkinPurchaseButtonClicked.SafeInvoke(Model.Id);
    }

    private void DisplayAsEmpty()
    {
        // Dima: dont forget to restore active state in case when using pooled object
        if (_txtId != null)
        {
            _txtId.gameObject.SetActive(false);
        }
        _txtPrice.gameObject.SetActive(false);
        _btnPurchase.gameObject.SetActive(false);
        _img.gameObject.SetActive(false);
    }

    private Color GetCurrencyColor(CurrencyType type)
    {
        var item = Array.Find(_currencyColors, (item) => item.Type == type);

        if (item == null)
        {
            return Color.magenta;
        }

        return item.Color;
    }
}
