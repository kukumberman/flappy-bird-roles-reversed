using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameplayHudModel : Observable
{
    public int Score;
}

public sealed class GameplayHudView : BaseHudWithModel<GameplayHudModel>
{
    public event Action OnPauseButtonClicked;

    [SerializeField]
    private Text _txtScore;

    [SerializeField]
    private Button _btnPause;

    protected override void OnEnable()
    {
        _btnPause.onClick.AddListener(ButtonPauseClickHandler);
    }

    protected override void OnDisable()
    {
        _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
    }

    protected override void OnModelChanged(GameplayHudModel model)
    {
        _txtScore.text = $"{model.Score}";
    }

    private void ButtonPauseClickHandler()
    {
        OnPauseButtonClicked.SafeInvoke();
    }
}

public sealed class GameplayHudMediator : Mediator<GameplayHudView>
{
    [Inject]
    private ScoreManager _scoreManager;

    [Inject]
    private HudManager _hudManager;

    private GameplayHudModel _viewModel;

    protected override void Show()
    {
        _view.OnPauseButtonClicked += View_OnPauseButtonClicked;
        _scoreManager.OnScoreChanged += ScoreManager_OnScoreChanged;

        _viewModel = new GameplayHudModel { Score = _scoreManager.Score, };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;
        _scoreManager.OnScoreChanged -= ScoreManager_OnScoreChanged;
    }

    private void ScoreManager_OnScoreChanged()
    {
        _viewModel.Score = _scoreManager.Score;
        _viewModel.SetChanged();
    }

    private void View_OnPauseButtonClicked()
    {
        _hudManager.ShowAdditional<PauseHudMediator>();
    }
}
