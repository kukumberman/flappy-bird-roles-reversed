using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

public sealed class LanguageCollectionModel : Observable
{
    public List<LanguageCollectionItemModel> ItemModels;
}

public sealed class LanguageCollectionView : BehaviourWithModel<LanguageCollectionModel>
{
    public event Action<string> OnItemClicked;

    [SerializeField]
    private LanguageCollectionItemView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    protected override void OnApplyModel(LanguageCollectionModel model)
    {
        if (model != null)
        {
            Create();
        }
    }

    protected override void OnModelChanged(LanguageCollectionModel model) { }

    private void Item_OnButtonClicked(string language)
    {
        OnItemClicked.SafeInvoke(language);
    }

    private void Create()
    {
        _contentParent.DestroyChildrens();

        for (int i = 0; i < Model.ItemModels.Count; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            item.Model = Model.ItemModels[i];
            item.OnButtonClicked += Item_OnButtonClicked;
        }
    }
}
