using System.Collections.Generic;
using UnityEngine;

public sealed class LevelView : MonoBehaviour
{
    public FlappyBirdController BirdController;
    public List<PipeView> PipePrefabs;
    public Transform PipeParent;

    [Header("Audio")]
    public RandomizedAudioSource AudioBirdSwing;
    public RandomizedAudioSource AudioBirdPipeHit;
    public RandomizedAudioSource AudioBirdGroundHit;
    public RandomizedAudioSource AudioScore;
    public RandomizedAudioSource AudioPipeConstruction;

    [Space]
    public ParallaxManager ParallaxManager;
    public CakeManager CakeManager;
    public DogManager DogManager;
    public AirplaneManager AirplaneManager;
}
