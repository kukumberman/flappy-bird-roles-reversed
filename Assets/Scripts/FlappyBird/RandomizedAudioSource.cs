using UnityEngine;

public sealed class RandomizedAudioSource : MonoBehaviour
{
    [SerializeField]
    private AudioManager _audioManager;

    [SerializeField]
    private AudioClip[] _clips;

    private int _lastRandomizedIndex;

    public bool IsActive
    {
        get => gameObject.activeSelf;
        set => gameObject.SetActive(value);
    }

    public void PlayRandomSound()
    {
        if (!IsActive)
        {
            return;
        }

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
        _audioManager.PlayOneShot(_clips[_lastRandomizedIndex]);
    }
}
