using Injection;
using Project;
using UnityEngine;

public sealed class SettingsManager
{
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

    public void Save()
    {
        _gameModel.Save();
    }
}
