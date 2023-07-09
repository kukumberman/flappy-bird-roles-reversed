using System.Collections.Generic;
using UnityEngine;

public sealed class LevelView : MonoBehaviour
{
    public FlappyBirdController BirdController;
    public List<PipeView> PipePrefabs;
    public Transform PipeParent;
    public GameObject GroundPlane;

    [Header("Audio")]
    public RandomizedAudioSource AudioBirdSwing;
    public RandomizedAudioSource AudioBirdHit;
    public RandomizedAudioSource AudioScore;
    public RandomizedAudioSource AudioPipeConstruction;

    public ParallaxManager ParallaxManager;
}
