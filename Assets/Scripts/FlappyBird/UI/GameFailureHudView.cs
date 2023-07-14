using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using Project.States;
using System;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameFailureHudModel : Observable
{
    public int Score;
    public int MaxScore;
}

public sealed class GameFailureHudView : BaseHudWithModel<GameFailureHudModel>
{
    public event Action OnRetryButtonClicked;
    public event Action OnMenuButtonClicked;

    [SerializeField]
    private Text _txtScore;

    [SerializeField]
    private Text _txtMaxScore;

    [SerializeField]
    private Button _btnRetry;

    [SerializeField]
    private Button _btnMenu;

    [SerializeField]
    private GameFailureHudViewAnimated _viewAnimated;

    protected override void OnEnable()
    {
        _btnRetry.onClick.AddListener(ButtonRetryClickHandler);
        _btnMenu.onClick.AddListener(ButtonMenuClickHandler);

        if (_viewAnimated != null)
        {
            _viewAnimated.DoAnimation();
        }
    }

    protected override void OnDisable()
    {
        _btnRetry.onClick.RemoveListener(ButtonRetryClickHandler);
        _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
    }

    protected override void OnModelChanged(GameFailureHudModel model)
    {
        _txtScore.text = $"{model.Score}";
        _txtMaxScore.text = $"{model.MaxScore}";
    }

    private void ButtonRetryClickHandler()
    {
        OnRetryButtonClicked.SafeInvoke();
    }

    private void ButtonMenuClickHandler()
    {
        OnMenuButtonClicked.SafeInvoke();
    }
}

public sealed class GameFailureHudMediator : Mediator<GameFailureHudView>
{
    [Inject]
    private ScoreManager _scoreManager;

    [Inject]
    private GameStateManager _gameStateManager;

    private GameFailureHudModel _viewModel;

    protected override void Show()
    {
        _view.OnRetryButtonClicked += View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked += View_OnMenuButtonClicked;

        _viewModel = new GameFailureHudModel
        {
            Score = _scoreManager.Score,
            MaxScore = _scoreManager.MaxScore,
        };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnRetryButtonClicked -= View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
    }

    private void View_OnRetryButtonClicked()
    {
        _gameStateManager.SwitchToState(new GameplayState());
    }

    private void View_OnMenuButtonClicked()
    {
        _gameStateManager.SwitchToState(new MainMenuState());
    }
}
