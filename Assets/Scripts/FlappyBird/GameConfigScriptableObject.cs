using UnityEngine;

[CreateAssetMenu]
public sealed class GameConfigScriptableObject : ScriptableObject
{
    public FlappyBirdSettings GameSettings;
    public DailyBonusReward[] DailyBonusRewards;

    [Header("Skins")]
    public SkinScriptableObject[] EyesSkins;
    public SkinScriptableObject[] FaceSkins;
    public SkinScriptableObject[] HeadSkins;
}
