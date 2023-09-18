using UnityEngine;

[CreateAssetMenu]
public sealed class GameConfigScriptableObject : ScriptableObject
{
    public FlappyBirdSettings GameSettings;
    public DailyBonusReward[] DailyBonusRewards;
}
