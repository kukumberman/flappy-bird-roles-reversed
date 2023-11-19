using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class SkinShopConfirmPopupModel : Observable
{
    public sealed class Localization
    {
        public string Question;
        public string Notification;
        public string OpenPremium;
        public string Cancel;
        public string Yes;
        public string No;
    }

    public bool EnoughMoney;
    public Sprite Sprite;
    public int PriceAmount;
    public CurrencyType PriceType;
    public Localization I18N;
}

public sealed class SkinShopConfirmPopupHudView : BaseHudWithModel<SkinShopConfirmPopupModel>
{
    public event Action<bool> OnConfirmed;
    public event Action OnClose;
    public event Action OnPremiumButtonClicked;

    [SerializeField]
    private Text _txtQuestion;

    [SerializeField]
    private Image _imgSkin;

    [SerializeField]
    private Text _txtPrice;

    [SerializeField]
    private Button _btnOpenPremium;

    [SerializeField]
    private Button _btnYes;

    [SerializeField]
    private Button _btnNo;

    [SerializeField]
    private Text _txtYes;

    [SerializeField]
    private Text _txtOpenPremium;

    [SerializeField]
    private Text _txtNo;

    [SerializeField]
    private PopupHudViewAnimated _popupAnimated;

    protected override void OnEnable()
    {
        _btnYes.onClick.AddListener(ButtonYesClickHandler);
        _btnOpenPremium.onClick.AddListener(ButtonPremiumClickHandler);
        _btnNo.onClick.AddListener(ButtonNoClickHandler);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnYes.onClick.RemoveListener(ButtonYesClickHandler);
        _btnOpenPremium.onClick.RemoveListener(ButtonPremiumClickHandler);
        _btnNo.onClick.RemoveListener(ButtonNoClickHandler);
    }

    protected override void OnModelChanged(SkinShopConfirmPopupModel model)
    {
        _txtQuestion.text = model.EnoughMoney ? model.I18N.Question : model.I18N.Notification;
        _txtOpenPremium.text = model.I18N.OpenPremium;
        _txtYes.text = model.I18N.Yes;
        _txtNo.text = model.EnoughMoney ? model.I18N.No : model.I18N.Cancel;
        _txtPrice.text = CurrencyManager.PrettyString(model.PriceType, model.PriceAmount);
        _txtPrice.color = model.EnoughMoney ? Color.white : Color.red;
        _imgSkin.sprite = model.Sprite;

        _btnOpenPremium.gameObject.SetActive(!model.EnoughMoney);
        _btnYes.gameObject.SetActive(model.EnoughMoney);
    }

    private void ButtonPremiumClickHandler()
    {
        OnPremiumButtonClicked.SafeInvoke();
    }

    private void ButtonYesClickHandler()
    {
        InvokeConfirmEvent(true);
    }

    private void ButtonNoClickHandler()
    {
        InvokeConfirmEvent(false);
    }

    private void InvokeConfirmEvent(bool value)
    {
        OnConfirmed.SafeInvoke(value);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoHideAnimation(InvokeCloseEvent);
        }
        else
        {
            InvokeCloseEvent();
        }
    }

    private void InvokeCloseEvent()
    {
        OnClose.SafeInvoke();
    }
}

public sealed class SkinShopConfirmPopupHudMediator : Mediator<SkinShopConfirmPopupHudView>
{
    public event Action<bool> OnConfirmed;
    public event Action OnClose;
    public event Action OnRequestPremium;

    [Inject]
    private LocalizationManager _localizationManager;

    [Inject]
    private CurrencyManager _currencyManager;

    private SkinShopConfirmPopupModel _viewModel;

    private readonly SkinScriptableObject _skin;

    public string SkinId => _skin.Id;

    public SkinShopConfirmPopupHudMediator(SkinScriptableObject skin)
    {
        _skin = skin;
    }

    protected override void Show()
    {
        _view.OnConfirmed += View_OnConfirmed;
        _view.OnClose += View_OnClose;
        _view.OnPremiumButtonClicked += View_OnPremiumButtonClicked;

        for (int i = 0; i < CurrencyManager.DefinedCurrencies.Length; i++)
        {
            var currency = _currencyManager.GetCurrency(CurrencyManager.DefinedCurrencies[i]);
            currency.OnAmountChanged += CurrencyItem_OnAmountChanged;
        }

        _viewModel = new SkinShopConfirmPopupModel
        {
            Sprite = _skin.Sprite,
            PriceAmount = _skin.Price.Amount,
            PriceType = _skin.Price.Type,
            EnoughMoney = IsEnoughMoney(),
            I18N = new SkinShopConfirmPopupModel.Localization(),
        };

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnConfirmed -= View_OnConfirmed;
        _view.OnClose -= View_OnClose;
        _view.OnPremiumButtonClicked -= View_OnPremiumButtonClicked;

        for (int i = 0; i < CurrencyManager.DefinedCurrencies.Length; i++)
        {
            var currency = _currencyManager.GetCurrency(CurrencyManager.DefinedCurrencies[i]);
            currency.OnAmountChanged -= CurrencyItem_OnAmountChanged;
        }
    }

    private void View_OnConfirmed(bool value)
    {
        OnConfirmed.SafeInvoke(value);
    }

    private void View_OnClose()
    {
        OnClose.SafeInvoke();
    }

    private void View_OnPremiumButtonClicked()
    {
        OnRequestPremium.SafeInvoke();
    }

    private void CurrencyItem_OnAmountChanged(CurrencyItem currency)
    {
        if (currency.Type == _skin.Price.Type)
        {
            var enoughMoney = IsEnoughMoney();
            if (_viewModel.EnoughMoney != enoughMoney)
            {
                _viewModel.EnoughMoney = enoughMoney;
                _viewModel.SetChanged();
            }
        }
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Question = _localizationManager.GetValue("skinshop_popup_question");
        _viewModel.I18N.Notification = _localizationManager.GetValue(
            "skinshop_popup_not_enough_money"
        );
        _viewModel.I18N.OpenPremium = _localizationManager.GetValue("skinshop_popup_open_premium");
        _viewModel.I18N.Cancel = _localizationManager.GetValue("skinshop_popup_cancel");
        _viewModel.I18N.Yes = _localizationManager.GetValue("skinshop_popup_yes");
        _viewModel.I18N.No = _localizationManager.GetValue("skinshop_popup_no");
    }

    private bool IsEnoughMoney()
    {
        return _currencyManager.GetCurrency(_skin.Price.Type).Amount > _skin.Price.Amount;
    }
}
