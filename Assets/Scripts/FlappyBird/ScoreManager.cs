using System;
using Injection;
using Project;

public sealed class ScoreManager
{
    public event Action OnScoreChanged;

    [Inject]
    private ProjectGameModel _gameModel;

    private int _score;

    public int Score
    {
        get => _score;
        set
        {
            if (_score != value)
            {
                _score = value;
                OnScoreChanged.SafeInvoke();
            }
        }
    }

    public int MaxScore => _gameModel.MaxScore;

    public void ApplyMaxScoreIfGreater()
    {
        if (_score > _gameModel.MaxScore)
        {
            ApplyMaxScore();
        }
    }

    public void ApplyMaxScore()
    {
        _gameModel.MaxScore = _score;
        _gameModel.Save();
    }
}
