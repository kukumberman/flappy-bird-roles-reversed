using UnityEngine;

public sealed class RandomizedAudioSource : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    private AudioClip[] _clips;

    private int _lastRandomizedIndex;

    public void PlayRandomSound()
    {
        if (_clips.Length == 0)
        {
            return;
        }
        var randomizedIndex = Random.Range(0, _clips.Length);
        if (_lastRandomizedIndex == randomizedIndex)
        {
            randomizedIndex = (randomizedIndex + 1) % _clips.Length;
        }
        _lastRandomizedIndex = randomizedIndex;
        _audioSource.PlayOneShot(_clips[_lastRandomizedIndex]);
    }
}
