using System;
using Injection;
using Project;

public sealed class CurrencyManager
{
    public event Action OnTotalCoinsChanged;
    public event Action OnCollectedCoinsChanged;

    [Inject]
    private ProjectGameModel _gameModel;

    private int _collectedCoins;

    public int TotalCoins
    {
        get => _gameModel.Coins;
        set
        {
            if (_gameModel.Coins != value)
            {
                _gameModel.Coins = value;
                _gameModel.Save();
                OnTotalCoinsChanged.SafeInvoke();
            }
        }
    }

    public int CollectedCoins
    {
        get => _collectedCoins;
        set
        {
            if (_collectedCoins != value)
            {
                _collectedCoins = value;
                OnCollectedCoinsChanged.SafeInvoke();
            }
        }
    }
}
