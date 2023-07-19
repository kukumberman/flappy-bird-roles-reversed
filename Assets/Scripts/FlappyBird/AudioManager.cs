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

    public void SetSfxState(bool active)
    {
        var value = active ? kAudioMixerDefaultValue : kAudioMixerMutedValue;
        _audioMixer.SetFloat(kAudioSfxVolumeName, value);
    }

    public void SetMusicState(bool active)
    {
        var value = active ? kAudioMixerDefaultValue : kAudioMixerMutedValue;
        _audioMixer.SetFloat(kAudioMusicVolumeName, value);
    }

    public void PlayOneShot(AudioClip clip)
    {
        _sfxSource.PlayOneShot(clip);
    }
}
