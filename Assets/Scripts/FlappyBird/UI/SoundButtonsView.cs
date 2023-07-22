using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class SoundButtonsView : MonoBehaviour
{
    public event Action OnSfxButtonClicked;
    public event Action OnMusicButtonClicked;

    [Serializable]
    private struct SpritePair
    {
        public Sprite On;
        public Sprite Off;
    }

    [SerializeField]
    private SpritePair _spritePairSfx;

    [SerializeField]
    private SpritePair _spritePairMusic;

    [SerializeField]
    private Button _btnSfx;

    [SerializeField]
    private Image _imgSfx;

    [SerializeField]
    private Button _btnMusic;

    [SerializeField]
    private Image _imgMusic;

    private void OnEnable()
    {
        _btnSfx.onClick.AddListener(ButtonSfxClickHandler);
        _btnMusic.onClick.AddListener(ButtonMusicClickHandler);
    }

    private void OnDisable()
    {
        _btnSfx.onClick.RemoveListener(ButtonSfxClickHandler);
        _btnMusic.onClick.RemoveListener(ButtonMusicClickHandler);
    }

    public void UpdateVisual(bool isSfxEnabled, bool isMusicEnabled)
    {
        _imgSfx.sprite = isSfxEnabled ? _spritePairSfx.On : _spritePairSfx.Off;
        _imgMusic.sprite = isMusicEnabled ? _spritePairMusic.On : _spritePairMusic.Off;
    }

    private void ButtonSfxClickHandler()
    {
        OnSfxButtonClicked.SafeInvoke();
    }

    private void ButtonMusicClickHandler()
    {
        OnMusicButtonClicked.SafeInvoke();
    }
}
