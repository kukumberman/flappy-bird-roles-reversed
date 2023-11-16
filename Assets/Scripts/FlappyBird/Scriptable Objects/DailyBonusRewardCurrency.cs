using Injection;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DailyBonusRewardCurrencyGold",
    menuName = "SO/Daily Bonus Rewards/Currency"
)]
public class DailyBonusRewardCurrency : DailyBonusReward
{
    [SerializeField]
    private CurrencyItem _currency;

    public override string Text => $"{_currency.Amount}";

    public override void Claim(Context context)
    {
        var currencyManager = context.Get<CurrencyManager>();
        currencyManager.GetCurrency(_currency.Type).Amount += _currency.Amount;
    }
}
