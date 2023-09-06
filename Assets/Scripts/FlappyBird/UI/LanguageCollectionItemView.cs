using System;
using Core;
using UnityEngine;
using UnityEngine.UI;

public sealed class LanguageCollectionItemModel : Observable
{
    public bool IsSelected;
    public string Language;
    public Sprite FlagSprite;
}

public sealed class LanguageCollectionItemView : BehaviourWithModel<LanguageCollectionItemModel>
{
    public event Action<string> OnButtonClicked;

    [SerializeField]
    private Image _imgFlag;

    [SerializeField]
    private Button _btn;

    [SerializeField]
    private GameObject _selection;

    protected override void OnEnable()
    {
        _btn.onClick.AddListener(ButtonClickHandler);
    }

    protected override void OnDisable()
    {
        _btn.onClick.RemoveListener(ButtonClickHandler);
    }

    protected override void OnModelChanged(LanguageCollectionItemModel model)
    {
        _imgFlag.sprite = model.FlagSprite;

        if (_selection != null)
        {
            _selection.SetActive(model.IsSelected);
        }
    }

    private void ButtonClickHandler()
    {
        OnButtonClicked.SafeInvoke(Model.Language);
    }
}
