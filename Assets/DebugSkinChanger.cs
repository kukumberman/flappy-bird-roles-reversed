using System.Collections.Generic;
using Game.Utilities;
using Injection;
using UnityEngine;
using Random = System.Random;

public sealed class DebugSkinChanger : MonoBehaviour
{
    [SerializeField]
    private KeyCode _keyCode;

    [SerializeField]
    private BirdSkinPreview _skinPreview;

    private int _faceSkinIndex;
    private int _headSkinIndex;
    private int _eyesSkinIndex;

    private SkinManager _skinManager;

    private List<SkinScriptableObject> _faceSkins = null;
    private List<SkinScriptableObject> _headSkins = null;
    private List<SkinScriptableObject> _eyesSkins = null;

    private Random _random;

    private void Start()
    {
        _random = new Random(System.DateTime.Now.Second);
    }

    private void Update()
    {
        if (Input.GetKeyDown(_keyCode))
        {
            RandomizeSkin();
        }
    }

    private void RandomizeSkin()
    {
        if (_skinManager == null)
        {
            Setup();
        }

        _faceSkinIndex = (_faceSkinIndex + 1) % _faceSkins.Count;
        _headSkinIndex = (_headSkinIndex + 1) % _headSkins.Count;
        _eyesSkinIndex = (_eyesSkinIndex + 1) % _eyesSkins.Count;

        _skinPreview.ApplySkin(_faceSkins[_faceSkinIndex], SkinSlotType.Face);
        _skinPreview.ApplySkin(_headSkins[_headSkinIndex], SkinSlotType.Head);
        _skinPreview.ApplySkin(_eyesSkins[_eyesSkinIndex], SkinSlotType.Eyes);
    }

    private void Setup()
    {
        _skinManager = Context.Current.Get<SkinManager>();

        _faceSkins = new List<SkinScriptableObject>(_skinManager.FaceSkins);
        _headSkins = new List<SkinScriptableObject>(_skinManager.HeadSkins);
        _eyesSkins = new List<SkinScriptableObject>(_skinManager.EyesSkins);

        var emptyCount = _skinManager.EyesSkins.Count * 2;
        for (int i = 0; i < emptyCount; i++)
        {
            _eyesSkins.Add(null);
        }

        _faceSkins.Shuffle(_random);
        _headSkins.Shuffle(_random);
        _eyesSkins.Shuffle(_random);
    }
}
