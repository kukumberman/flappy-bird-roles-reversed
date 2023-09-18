using Injection;
using UnityEngine;

public abstract class DailyBonusReward : ScriptableObject
{
    [SerializeField]
    private Sprite _sprite;

    public Sprite Sprite => _sprite;

    public abstract string Text { get; }

    public abstract void Claim(Context context);
}
