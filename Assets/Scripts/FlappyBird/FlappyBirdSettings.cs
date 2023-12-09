using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class FlappyBirdSettings
{
    public PlatformSettings PlatformHorizontal;
    public PlatformSettings PlatformVertical;
    public BirdProperties Bird;
    public PipeProperties Pipe;
    public UserInterfaceProperties UI;
    public PreferencesProperties Preferences;
    public CreditsProperties Credits;
    public DailyBonusProperties DailyBonus;
    public FreeRewardProperties FreeReward;

    public float DogSpawnChance01;
}

[Serializable]
public sealed class PlatformSettings
{
    public float CameraFov;
}

[Serializable]
public sealed class BirdProperties
{
    public float JumpHeight;
    public float MaxRotationAngle;
    public float Gravity;
    public float HorizontalPosition01;
    public int StartHeightIndex;
    public float[] HeightPoints;
    public float ChangeHeightTimeDelay;
    public float AutoJumpDelayInSeconds;
    public Vector2 KnockbackForce;
    public float RotationTweenDuration;
}

[Serializable]
public sealed class PipeProperties
{
    public int EasySpawnCount;
    public float EasyVerticalGap;
    public float VerticalGap;
    public float HorizontalGap;
    public float HorizontalSpeed;
    public float AutoConstructDistance;
    public float VerticalSmoothness01;
}

[Serializable]
public sealed class UserInterfaceProperties
{
    public float FailureHudDelayInSeconds;
    public float FailureHudDelayInSecondsWithDog;
}

[Serializable]
public sealed class PreferencesProperties
{
    public float MinSensitivity;
    public float MaxSensitivity;
    public bool AudioEnabledByDefault;
    public bool UseSecuredSave;
    public bool UseSecuredSaveInEditor;
}

public enum SkinSlotType
{
    Face,
    Head,
    Eyes,
}

[Serializable]
public sealed class DailyBonusProperties
{
    public int IntervalSecondsEditor;
    public int IntervalSecondsProduction;
    public bool ValidateCombo;
}

[Serializable]
public sealed class FreeRewardProperties
{
    public int IntervalSecondsEditor;
    public int IntervalSecondsProduction;
    public CurrencyItem Currency;
}

[Serializable]
public sealed class CreditsProperties
{
    public List<CreditsEntry> Entries;
}

[Serializable]
public sealed class CreditsEntry
{
    public string Title;
    public string[] Names;
}
