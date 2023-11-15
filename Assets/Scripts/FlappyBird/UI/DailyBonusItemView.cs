using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class DailyBonusItemModel : Observable
{
    public sealed class Localization
    {
        public string Popup;
        public string Top;
        public string Bottom;
    }

    public Localization I18N;
    public int Index;
    public Sprite Sprite;
    public bool IsCollected;
    public bool IsPopupActive;
}

public sealed class DailyBonusItemView : BehaviourWithModel<DailyBonusItemModel>
{
    public event Action<int> OnButtonClicked;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private Button _btn;

    [SerializeField]
    private Image _img;

    [SerializeField]
    private Text _txtPopup;

    [SerializeField]
    private GameObject _contentPopup;

    [SerializeField]
    private GameObject _contentAvailable;

    [SerializeField]
    private GameObject _contentCollected;

    [SerializeField]
    private Text _txtTop;

    [SerializeField]
    private Text _txtBottom;

    protected override void OnEnable()
    {
        _btn.onClick.AddListener(ButtonClickHandler);
    }

    protected override void OnDisable()
    {
        _btn.onClick.RemoveListener(ButtonClickHandler);
    }

    protected override void OnModelChanged(DailyBonusItemModel model)
    {
        _txtPopup.text = model.I18N.Popup;
        _txtTop.text = model.I18N.Top;
        _img.sprite = model.Sprite;
        _txtBottom.text = model.I18N.Bottom;
        _contentCollected.SetActive(model.IsCollected);
        _contentPopup.SetActive(model.IsPopupActive);
        _contentAvailable.SetActive(model.IsPopupActive);
    }

    public void SetAlpha(float value01)
    {
        _canvasGroup.blocksRaycasts = value01 >= 1;
        _canvasGroup.alpha = value01;
    }

    private void ButtonClickHandler()
    {
        OnButtonClicked.SafeInvoke(Model.Index);
    }
}
