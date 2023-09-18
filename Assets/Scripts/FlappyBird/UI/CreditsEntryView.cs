using Core;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public sealed class CreditsEntryModel : Observable
{
    public CreditsEntry Entry;
}

public sealed class CreditsEntryView : BehaviourWithModel<CreditsEntryModel>
{
    [SerializeField]
    private Text _txtTitle;

    [SerializeField]
    private Transform _contentParent;

    [SerializeField]
    private Text _txtNamePrefab;

    protected override void OnApplyModel(CreditsEntryModel model)
    {
        if (model == null)
        {
            return;
        }

        _txtTitle.text = model.Entry.Title;

        for (int i = 0; i < model.Entry.Names.Length; i++)
        {
            var item = Instantiate(_txtNamePrefab, _contentParent);
            item.gameObject.SetActive(true);
            item.text = model.Entry.Names[i];
        }
    }

    protected override void OnModelChanged(CreditsEntryModel model) { }
}
