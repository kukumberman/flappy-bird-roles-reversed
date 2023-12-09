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
    public RandomizedAudioSource AudioCoin;
    public RandomizedAudioSource AudioPopOnClick;
    public RandomizedAudioSource AudioSkinEquip;

    [Header("Skin")]
    public BirdSkinPreview GameplayPreview;
    public BirdSkinPreview ShopPreview;

    [Space]
    public FloatingCurrencyPickupText FloatingCurrencyTextPrefab;
    public FloatingCurrencyPickupText PrefabFloatingTextUI;
}
