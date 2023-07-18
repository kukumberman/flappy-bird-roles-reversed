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
    public int PreviousMaxScore;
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
    private GameObject _newScore;

    [SerializeField]
    private Button _btnRetry;

    [SerializeField]
    private Button _btnMenu;

    [SerializeField]
    private GameFailureHudViewAnimated _viewAnimated;

    [SerializeField]
    private bool _animateScore;

    [SerializeField]
    private ScoreViewAnimated _scoreAnimated;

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
        if (_animateScore && _scoreAnimated != null)
        {
            _scoreAnimated.DoAnimation(model.Score, model.PreviousMaxScore);
        }
        else
        {
            var newMaxScore = model.Score > model.PreviousMaxScore;
            var maxScore = newMaxScore ? model.Score : model.PreviousMaxScore;
            _txtScore.text = $"{model.Score}";
            _txtMaxScore.text = $"{maxScore}";
            _newScore.SetActive(newMaxScore);
        }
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
    private GameStateManager _gameStateManager;

    private GameFailureHudModel _viewModel;

    private int _score;
    private int _previousMaxScore;

    public GameFailureHudMediator(int score, int previousMaxScore)
    {
        _score = score;
        _previousMaxScore = previousMaxScore;
    }

    protected override void Show()
    {
        _view.OnRetryButtonClicked += View_OnRetryButtonClicked;
        _view.OnMenuButtonClicked += View_OnMenuButtonClicked;

        _viewModel = new GameFailureHudModel
        {
            Score = _score,
            PreviousMaxScore = _previousMaxScore,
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
