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

    public int Total => _gameModel.Total;

    public void ApplyMaxScoreIfGreater()
    {
        _gameModel.Total += _score;

        if (_score > _gameModel.MaxScore)
        {
            _gameModel.MaxScore = _score;
        }

        _gameModel.Save();
    }
}
