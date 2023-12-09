using System;
using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.UI;

public sealed class SkinShopCollectionModel : Observable
{
    public List<SkinShopCollectionItemModel> Items;
}

public sealed class SkinShopCollectionView : BehaviourWithModel<SkinShopCollectionModel>
{
    public event Action<string> OnSkinMainButtonClicked;
    public event Action<string> OnSkinPurchaseButtonClicked;

    [SerializeField]
    private SkinShopCollectionItemView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    [SerializeField]
    private ScrollRect _scrollRect;

    protected override void OnModelChanged(SkinShopCollectionModel model)
    {
        ResetScrollPosition();

        _contentParent.DestroyChildrens();

        for (int i = 0; i < model.Items.Count; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            item.Model = model.Items[i];
            item.OnSkinMainButtonClicked += Item_OnSkinMainButtonClicked;
            item.OnSkinPurchaseButtonClicked += Item_OnSkinPurchaseButtonClicked;
        }
    }

    private void Item_OnSkinMainButtonClicked(string id)
    {
        OnSkinMainButtonClicked.SafeInvoke(id);
    }

    private void Item_OnSkinPurchaseButtonClicked(string id)
    {
        OnSkinPurchaseButtonClicked.SafeInvoke(id);
    }

    private void ResetScrollPosition()
    {
        _scrollRect.StopMovement();

        var rectTransform = _contentParent as RectTransform;
        var pos = rectTransform.anchoredPosition;
        pos.y = 0;
        rectTransform.anchoredPosition = pos;
    }
}
