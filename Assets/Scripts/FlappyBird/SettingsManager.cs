using System;
using Injection;
using Project;
using UnityEngine;

public sealed class SettingsManager
{
    public event Action OnSfxStateChanged;
    public event Action OnMusicStateChanged;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private AudioManager _audioManager;

    public float SfxVolume01
    {
        get => Mathf.Clamp01(_gameModel.SfxVolume01);
        set
        {
            _gameModel.SfxVolume01 = Mathf.Clamp01(value);
            _audioManager.SetSfxVolume(_gameModel.IsSfxEnabled, _gameModel.SfxVolume01);
        }
    }

    public float MusicVolume01
    {
        get => Mathf.Clamp01(_gameModel.MusicVolume01);
        set
        {
            _gameModel.MusicVolume01 = Mathf.Clamp01(value);
            _audioManager.SetMusicVolume(_gameModel.IsMusicEnabled, _gameModel.MusicVolume01);
        }
    }

    public bool IsSfxEnabled
    {
        get => _gameModel.IsSfxEnabled;
        set
        {
            _gameModel.IsSfxEnabled = value;
            _audioManager.SetSfxVolume(_gameModel.IsSfxEnabled, _gameModel.SfxVolume01);
            OnSfxStateChanged.SafeInvoke();
        }
    }

    public bool IsMusicEnabled
    {
        get => _gameModel.IsMusicEnabled;
        set
        {
            _gameModel.IsMusicEnabled = value;
            _audioManager.SetMusicVolume(_gameModel.IsMusicEnabled, _gameModel.MusicVolume01);
            OnMusicStateChanged.SafeInvoke();
        }
    }

    public void Save()
    {
        _gameModel.Save();
    }

    public void ApplyAudio()
    {
        _audioManager.SetSfxVolume(_gameModel.IsSfxEnabled, _gameModel.SfxVolume01);
        _audioManager.SetMusicVolume(_gameModel.IsMusicEnabled, _gameModel.MusicVolume01);
    }
}
