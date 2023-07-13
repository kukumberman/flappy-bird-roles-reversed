using UnityEngine;
using UnityEngine.Audio;

public sealed class AudioManager : MonoBehaviour
{
    private const float kAudioMixerMutedValue = -80;
    private const float kAudioMixerDefaultValue = 0;

    private const string kAudioMasterVolumeName = "MasterVolume";

    [SerializeField]
    private AudioMixer _audioMixer;

    public void ChangeVolume(bool active)
    {
        var value = active ? kAudioMixerDefaultValue : kAudioMixerMutedValue;
        _audioMixer.SetFloat(kAudioMasterVolumeName, value);
    }
}
