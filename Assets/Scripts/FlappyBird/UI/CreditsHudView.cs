using System;
using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Project.Config;
using UnityEngine;
using UnityEngine.UI;

public sealed class CreditsHudModel : Observable
{
    public CreditsEntry[] Entries;
}

public sealed class CreditsHudView : BaseHudWithModel<CreditsHudModel>
{
    public event Action OnCloseButtonClicked;

    [SerializeField]
    private Button _btnClose;

    [SerializeField]
    private CreditsEntryView _itemPrefab;

    [SerializeField]
    private Transform _contentParent;

    protected override void OnEnable()
    {
        _btnClose.onClick.AddListener(ButtonCloseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
    }

    private void ButtonCloseClickHandler()
    {
        OnCloseButtonClicked.SafeInvoke();
    }

    protected override void OnApplyModel(CreditsHudModel model)
    {
        _contentParent.DestroyChildrens();

        for (int i = 0; i < model.Entries.Length; i++)
        {
            var item = Instantiate(_itemPrefab, _contentParent);
            item.Model = new CreditsEntryModel() { Entry = model.Entries[i], };
        }
    }

    protected override void OnModelChanged(CreditsHudModel model) { }
}

public sealed class CreditsHudMediator : Mediator<CreditsHudView>
{
    public event Action OnClose;

    [Inject]
    private ProjectGameConfig _gameConfig;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;

        _view.Model = new CreditsHudModel
        {
            Entries = _gameConfig.GameSettings.Credits.Entries.ToArray(),
        };
    }

    protected override void Hide()
    {
        _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
    }

    private void View_OnCloseButtonClicked()
    {
        OnClose.SafeInvoke();
    }
}
