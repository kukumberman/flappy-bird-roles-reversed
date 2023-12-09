using System;
using System.Linq;
using Injection;
using Project;

public sealed class CurrencyManager
{
    public static readonly CurrencyType[] DefinedCurrencies = Enum.GetValues(typeof(CurrencyType))
        .Cast<CurrencyType>()
        .ToArray();

    public static string[] PremiumItemIds = new string[]
    {
        "store_currency_coins_1",
        "store_currency_coins_2",
        "store_currency_coins_3",
        "store_currency_diamonds_1",
        "store_currency_diamonds_2",
        "store_currency_diamonds_3",
    };

    [Inject]
    private ProjectGameModel _gameModel;

    private CurrencyWallet _gameplayWallet;

    public CurrencyWallet MainWallet => _gameModel.Wallet;
    public CurrencyWallet GameplayWallet => _gameplayWallet;

    public CurrencyManager()
    {
        _gameplayWallet = new();

        for (int i = 0; i < DefinedCurrencies.Length; i++)
        {
            var type = DefinedCurrencies[i];
            _gameplayWallet.GetCurrency(type);
        }
    }

    public void Setup()
    {
        // Dima: fix when user have save file with no wallet
        if (_gameModel.Wallet == null)
        {
            _gameModel.Wallet = new CurrencyWallet();
        }

        for (int i = 0; i < DefinedCurrencies.Length; i++)
        {
            var type = DefinedCurrencies[i];
            _gameModel.Wallet.GetCurrency(type);
        }
    }

    public void Save()
    {
        _gameModel.Save();
    }

    public void ResetCollectedCurrency()
    {
        for (int i = 0, length = _gameplayWallet.Items.Count; i < length; i++)
        {
            _gameplayWallet.Items[i].SetValueWithoutNotify(0);
        }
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
        }
    }

    public static string PrettyCurrencyAsSprite(CurrencyType type)
    {
        return string.Format("<sprite name=\"{0}\">", type.ToString());
    }

    public static string PrettyString(CurrencyType type, int amount)
    {
        return string.Format("{0} {1}", PrettyCurrencyAsSprite(type), amount);
    }
}
