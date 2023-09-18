using Injection;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DailyBonusRewardCurrencyGold",
    menuName = "SO/Daily Bonus Rewards/Currency Gold"
)]
public class DailyBonusRewardCurrencyGold : DailyBonusReward
{
    [SerializeField]
    private int _amount;

    public override string Text => $"{_amount}";

    public override void Claim(Context context)
    {
        var currencyManager = context.Get<CurrencyManager>();
        currencyManager.TotalCoins += _amount;
    }
}
