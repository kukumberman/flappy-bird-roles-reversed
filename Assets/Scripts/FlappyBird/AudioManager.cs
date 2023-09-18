using UnityEngine;
using UnityEngine.Audio;

public sealed class AudioManager : MonoBehaviour
{
    private const float kAudioMixerMutedValue = -80;
    private const float kAudioMixerDefaultValue = 0;

    private const string kAudioMasterVolumeName = "MasterVolume";
    private const string kAudioSfxVolumeName = "SfxVolume";
    private const string kAudioMusicVolumeName = "MusicVolume";

    [SerializeField]
    private AudioMixer _audioMixer;

    [SerializeField]
    private AudioSource _sfxSource;

    [SerializeField]
    private AudioSource _musicSource;

    [SerializeField]
    private float _pitchValueWhenPaused;

    public void SetSfxVolume(bool active, float value01)
    {
        var value = active ? ConvertToAudioMixer(value01) : kAudioMixerMutedValue;
        _audioMixer.SetFloat(kAudioSfxVolumeName, value);
    }

    public void SetMusicVolume(bool active, float value01)
    {
        var value = active ? ConvertToAudioMixer(value01) : kAudioMixerMutedValue;
        _audioMixer.SetFloat(kAudioMusicVolumeName, value);
    }

    public void PlayOneShot(AudioClip clip)
    {
        _sfxSource.PlayOneShot(clip);
    }

    public void SetPauseEffect(bool active)
    {
        _musicSource.pitch = active ? _pitchValueWhenPaused : 1;
    }

    private static float ConvertToAudioMixer(float value01)
    {
        return LogarithmicIsBetter(value01);
    }

    private static float LogarithmicIsBetter(float value01)
    {
        float value = Mathf.Clamp(value01, (float)1e-6, 1);
        return Mathf.Log10(value) * 20;
    }
}
