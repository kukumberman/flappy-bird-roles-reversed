using UnityEngine;
using UnityEngine.Splines;

public enum AirplaneType
{
    Plane,
    Helicopter,
}

public sealed class AirplaneManager : MonoBehaviour
{
    [System.Serializable]
    public class Data
    {
        public AudioClip AudioClip;
        public SplineContainer[] Splines;
    }

    [SerializeField]
    private Vector2 _minMaxSpawnTimeInSeconds;

    [SerializeField]
    private SplineAnimate _splineAnimate;

    [SerializeField]
    private AirplaneView[] _airplanes;

    [SerializeField]
    private Data _planeData;

    [SerializeField]
    private Data _helicopterData;

    [SerializeField]
    private AudioSource _audioSource;

    private int _lastRandomizedIndex;
    private bool _isActive;
    private bool _isActivePreviousFrame;
    private float _time;
    private bool _isPaused;

    public bool IsAudioActive
    {
        get => !_audioSource.mute;
        set => _audioSource.mute = !value;
    }

    private void Awake()
    {
        _time = _minMaxSpawnTimeInSeconds.x;

        HideAll();
    }

    private void Update()
    {
        _isActive = _splineAnimate.NormalizedTime > 0 && _splineAnimate.NormalizedTime < 1;

        if (_isActive != _isActivePreviousFrame)
        {
            OnActiveStateChanged();
        }

        _isActivePreviousFrame = _isActive;

        if (!_isPaused && !_isActive)
        {
            _time -= Time.deltaTime;
        }

        if (_time < 0)
        {
            _time = Random.Range(_minMaxSpawnTimeInSeconds.x, _minMaxSpawnTimeInSeconds.y);

            PlayRandom();
        }
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    public void PlayRandom()
    {
        var randomizedIndex = Random.Range(0, _airplanes.Length);
        if (_lastRandomizedIndex == randomizedIndex)
        {
            randomizedIndex = (randomizedIndex + 1) % _airplanes.Length;
        }
        _lastRandomizedIndex = randomizedIndex;

        SetActive(randomizedIndex);

        var data =
            _airplanes[randomizedIndex].AirplaneType == AirplaneType.Helicopter
                ? _helicopterData
                : _planeData;

        var splineIndex = Random.Range(0, data.Splines.Length);
        _splineAnimate.Container = data.Splines[splineIndex];
        _splineAnimate.Restart(true);

        _audioSource.clip = data.AudioClip;
        _audioSource.enabled = true;
        _audioSource.Play();
    }

    public void OnPauseChanged(bool isPaused)
    {
        _isPaused = isPaused;

        if (_isActive)
        {
            if (isPaused)
            {
                _splineAnimate.Pause();
                _audioSource.Pause();
            }
            else
            {
                _splineAnimate.Play();
                _audioSource.UnPause();
            }
        }

        for (int i = 0, length = _airplanes.Length; i < length; i++)
        {
            _airplanes[i].OnPauseChanged(isPaused);
        }
    }

    private void SetActive(int index)
    {
        for (int i = 0, length = _airplanes.Length; i < length; i++)
        {
            _airplanes[i].gameObject.SetActive(i == index);
        }
    }

    private void HideAll()
    {
        SetActive(-1);
    }

    private void OnActiveStateChanged()
    {
        _audioSource.enabled = _isActive;

        if (!_isActive)
        {
            HideAll();
        }
    }
}
