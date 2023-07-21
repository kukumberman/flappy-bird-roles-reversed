using System;
using UnityEngine;

[Serializable]
public sealed class FlappyBirdSettings
{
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
    public float PipeVerticalGap;
    public float PipeHorizontalGap;
    public float PipeHorizontalSpeed;
    public float PipeAutoConstructDistance;
    public float PipeVerticalSmoothness01;
    public float DogSpawnChance01;
    public float FailureHudDelayInSeconds;
    public float FailureHudDelayInSecondsWithDog;
    public bool AudioEnabledByDefault;
    public bool UseSecuredSave;
}
