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
        public string Yes;
        public string No;
    }

    public Sprite Sprite;
    public int PriceAmount;
    public CurrencyType PriceType;
    public Localization I18N;
}

public sealed class SkinShopConfirmPopupHudView : BaseHudWithModel<SkinShopConfirmPopupModel>
{
    public event Action<bool> OnConfirmed;
    public event Action OnClose;

    [SerializeField]
    private Text _txtQuestion;

    [SerializeField]
    private Image _imgSkin;

    [SerializeField]
    private Text _txtPrice;

    [SerializeField]
    private Button _btnYes;

    [SerializeField]
    private Button _btnNo;

    [SerializeField]
    private Text _txtYes;

    [SerializeField]
    private Text _txtNo;

    [SerializeField]
    private PopupHudViewAnimated _popupAnimated;

    protected override void OnEnable()
    {
        _btnYes.onClick.AddListener(ButtonYesClickHandler);
        _btnNo.onClick.AddListener(ButtonNoClickHandler);

        if (_popupAnimated != null)
        {
            _popupAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnYes.onClick.RemoveListener(ButtonYesClickHandler);
        _btnNo.onClick.RemoveListener(ButtonNoClickHandler);
    }

    protected override void OnModelChanged(SkinShopConfirmPopupModel model)
    {
        _txtQuestion.text = model.I18N.Question;
        _txtYes.text = model.I18N.Yes;
        _txtNo.text = model.I18N.No;
        _txtPrice.text = CurrencyManager.PrettyString(model.PriceType, model.PriceAmount);
        _imgSkin.sprite = model.Sprite;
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

    [Inject]
    private LocalizationManager _localizationManager;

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

        _viewModel = new SkinShopConfirmPopupModel
        {
            Sprite = _skin.Sprite,
            PriceAmount = _skin.Price.Amount,
            PriceType = _skin.Price.Type,
            I18N = new SkinShopConfirmPopupModel.Localization(),
        };

        PopulateLocalizedText();

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnConfirmed -= View_OnConfirmed;
        _view.OnClose -= View_OnClose;
    }

    private void View_OnConfirmed(bool value)
    {
        OnConfirmed.SafeInvoke(value);
    }

    private void View_OnClose()
    {
        OnClose.SafeInvoke();
    }

    private void PopulateLocalizedText()
    {
        _viewModel.I18N.Question = _localizationManager.GetValue("skinshop_popup_question");
        _viewModel.I18N.Yes = _localizationManager.GetValue("skinshop_popup_yes");
        _viewModel.I18N.No = _localizationManager.GetValue("skinshop_popup_no");
    }
}
