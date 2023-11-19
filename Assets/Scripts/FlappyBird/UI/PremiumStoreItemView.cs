using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class PremiumStoreItemModel : Observable
{
    public string Id;
    public CurrencyType CurrencyType;
    public Sprite BackgroundSprite;
    public Sprite Sprite;
    public string PriceText;
    public string RewardText;
}

public sealed class PremiumStoreItemView : BehaviourWithModel<PremiumStoreItemModel>
{
    public event Action<string> OnPurchaseButtonClicked;

    [SerializeField]
    private Image _imgBackground;

    [SerializeField]
    private Image _imgIcon;

    [SerializeField]
    private Text _txtReward;

    [SerializeField]
    private Text _txtPrice;

    [SerializeField]
    private Button _btnPurchase;

    [SerializeField]
    private GameObject[] _fxContents;

    protected override void OnEnable()
    {
        _btnPurchase.onClick.AddListener(ButtonPurchaseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPurchase.onClick.RemoveListener(ButtonPurchaseClickHandler);
    }

    protected override void OnApplyModel(PremiumStoreItemModel model)
    {
        if (model == null)
        {
            return;
        }

        _imgBackground.sprite = model.BackgroundSprite;
        _imgIcon.sprite = model.Sprite;
        _txtReward.text = model.RewardText;
        _txtPrice.text = model.PriceText;

        for (int i = 0; i < _fxContents.Length; i++)
        {
            UpdateFX(_fxContents[i]);
        }
    }

    protected override void OnModelChanged(PremiumStoreItemModel model) { }

    private void ButtonPurchaseClickHandler()
    {
        OnPurchaseButtonClicked.SafeInvoke(Model.Id);
    }

    private void UpdateFX(GameObject fxContent)
    {
        for (int i = 0, length = fxContent.transform.childCount; i < length; i++)
        {
            var child = fxContent.transform.GetChild(i);
            var active = child.name.Contains(Model.CurrencyType.ToString());
            child.gameObject.SetActive(active);
        }
    }
}
