using Core;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public sealed class GameplayHudModel : Observable
{
    public int Score;
}

public sealed class GameplayHudView : BaseHudWithModel<GameplayHudModel>
{
    [SerializeField]
    private Text _txtScore;

    protected override void OnEnable() { }

    protected override void OnDisable() { }

    protected override void OnModelChanged(GameplayHudModel model)
    {
        _txtScore.text = $"{model.Score}";
    }
}

public sealed class GameplayHudMediator : Mediator<GameplayHudView>
{
    [Inject]
    private ScoreManager _scoreManager;

    private GameplayHudModel _viewModel;

    protected override void Show()
    {
        _scoreManager.OnScoreChanged += ScoreManager_OnScoreChanged;

        _viewModel = new GameplayHudModel { Score = _scoreManager.Score, };

        _view.Model = _viewModel;
    }

    protected override void Hide()
    {
        _scoreManager.OnScoreChanged -= ScoreManager_OnScoreChanged;
    }

    private void ScoreManager_OnScoreChanged()
    {
        _viewModel.Score = _scoreManager.Score;
        _viewModel.SetChanged();
    }
}
