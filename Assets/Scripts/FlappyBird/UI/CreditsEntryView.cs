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

    [SerializeField]
    private CanvasGroup _canvasGroup;

    private string _originalName;

    public RectTransform rectTransform => transform as RectTransform;

    private void Awake()
    {
        _originalName = gameObject.name;
    }

    protected override void OnApplyModel(CreditsEntryModel model)
    {
        if (model == null)
        {
            return;
        }

        gameObject.name = _originalName + model.Entry.Title;

        _txtTitle.text = model.Entry.Title;

        for (int i = 0; i < model.Entry.Names.Length; i++)
        {
            var item = Instantiate(_txtNamePrefab, _contentParent);
            item.gameObject.SetActive(true);
            item.text = model.Entry.Names[i];
        }
    }

    protected override void OnModelChanged(CreditsEntryModel model) { }

    public void SetAlpha(float alpha)
    {
        _canvasGroup.alpha = alpha;
    }
}
