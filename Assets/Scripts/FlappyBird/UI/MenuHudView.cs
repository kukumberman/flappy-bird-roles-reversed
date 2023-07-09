using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project.States;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class MenuHudModel : Observable
{
    public int MaxScore;
}

public sealed class MenuHudView : BaseHudWithModel<MenuHudModel>
{
    public event Action OnPlayButtonClicked;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnPlay;

    protected override void OnEnable()
    {
        _btnPlay.onClick.AddListener(ButtonPlayerClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPlay.onClick.RemoveListener(ButtonPlayerClickHandler);
    }

    protected override void OnModelChanged(MenuHudModel model)
    {
        _txtMaxScore.text = $"{model.MaxScore}";
    }

    private void ButtonPlayerClickHandler()
    {
        OnPlayButtonClicked.SafeInvoke();
    }
}

public sealed class MenuHudMediator : Mediator<MenuHudView>
{
    [Inject]
    private ScoreManager _scoreManager;

    [Inject]
    private GameStateManager _gameStateManager;

    private MenuHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPlayButtonClicked += View_OnPlayButtonClicked;

        _viewModel = new MenuHudModel { MaxScore = _scoreManager.MaxScore, };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
    }

    private void View_OnPlayButtonClicked()
    {
        _gameStateManager.SwitchToState(new GameplayState());
    }
}
