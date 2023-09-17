using Game.Core.UI;
using Game.UI.Hud;
using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class CreditsHudView : BaseHud
{
    public event Action OnCloseButtonClicked;

    [SerializeField]
    private Button _btnClose;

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
}

public sealed class CreditsHudMediator : Mediator<CreditsHudView>
{
    public event Action OnClose;

    protected override void Show()
    {
        _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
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
