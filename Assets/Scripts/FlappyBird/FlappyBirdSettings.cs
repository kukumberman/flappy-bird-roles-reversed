using System;

[Serializable]
public sealed class FlappyBirdSettings
{
    public float BirdJumpHeight;
    public float BirdRotationAmount;
    public float BirdGravity;
    public float[] BirdHeightPoints;
    public float BirdChangeHeightTimeDelay;
    public float BirdAutoJumpDelayInSeconds;
    public float PipeVerticalGap;
    public float PipeHorizontalGap;
    public float PipeHorizontalSpeed;
    public float PipeConstructCooldown;
    public float PipeAutoConstructDistance;
    public float PipeVerticalSmoothness01;
    public bool AudioEnabledByDefault;
    public bool UseSecuredSave;
}
