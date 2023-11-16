using System;
using System.Linq;
using Injection;
using Project;

public sealed class CurrencyManager
{
    public static readonly CurrencyType[] DefinedCurrencies = Enum.GetValues(typeof(CurrencyType))
        .Cast<CurrencyType>()
        .ToArray();

    [Inject]
    private ProjectGameModel _gameModel;

    private CurrencyWallet _gameplayWallet;

    public CurrencyManager()
    {
        ResetCollectedCurrency();
    }

    public void ResetCollectedCurrency()
    {
        _gameplayWallet = new();
    }

    public CurrencyItem GetCurrency(CurrencyType type)
    {
        if (_gameModel.Wallet == null)
        {
            _gameModel.Wallet = new CurrencyWallet();
        }

        return _gameModel.Wallet.GetCurrency(type);
    }

    public CurrencyItem GetCollectedCurrency(CurrencyType type)
    {
        return _gameplayWallet.GetCurrency(type);
    }

    public void TransferCollectedCurrencyToStash()
    {
        for (int i = 0; i < DefinedCurrencies.Length; i++)
        {
            var type = DefinedCurrencies[i];
            var first = GetCurrency(type);
            var second = GetCollectedCurrency(type);
            first.Amount += second.Amount;
            second.SetValueWithoutNotify(0);
        }
    }

    public static string PrettyString(CurrencyType type, int amount)
    {
        return string.Format("<sprite name=\"{0}\"> {1}", type.ToString(), amount);
    }
}
