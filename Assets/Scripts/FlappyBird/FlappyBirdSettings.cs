using System;
using UnityEngine;

[Serializable]
public sealed class FlappyBirdSettings
{
    public PlatformSettings PlatformHorizontal;
    public PlatformSettings PlatformVertical;

    public float BirdJumpHeight;
    public float BirdRotationAmount;
    public float BirdGravity;
    public float BirdHorizontal01;
    public int StartHeightIndex;
    public float[] BirdHeightPoints;
    public float BirdChangeHeightTimeDelay;
    public float BirdAutoJumpDelayInSeconds;
    public Vector2 BirdKnockbackForce;
    public float BirdRotationTweenDuration;
    public VibrationSettings BirdHitVibration;
    public float PipeVerticalGap;
    public float PipeHorizontalGap;
    public float PipeHorizontalSpeed;
    public float PipeAutoConstructDistance;
    public float PipeVerticalSmoothness01;
    public float DogSpawnChance01;
    public float FailureHudDelayInSeconds;
    public float FailureHudDelayInSecondsWithDog;
    public bool OverrideSupporterPackPriceText;
    public string SupporterPackPriceText;
    public bool AudioEnabledByDefault;
    public bool UseSecuredSave;
}

[Serializable]
public sealed class PlatformSettings
{
    public float CameraFov;
}

[Serializable]
public sealed class VibrationSettings
{
    public float Frequency;
    public float Duration;
}
