using UnityEngine;
using UnityEngine.Splines;

public enum AirplaneType
{
    Plane,
    Helicopter,
}

public sealed class AirplaneManager : MonoBehaviour
{
    [SerializeField]
    private Vector2 _minMaxSpawnTimeInSeconds;

    [SerializeField]
    private SplineAnimate _splineAnimate;

    [SerializeField]
    private SplineContainer[] _splinesForPlane;

    [SerializeField]
    private SplineContainer[] _splinesForHelicopter;

    [SerializeField]
    private AirplaneView[] _airplanes;

    private int _lastRandomizedIndex;
    private bool _isActive;
    private float _time;
    private bool _isPaused;

    private void Awake()
    {
        _time = _minMaxSpawnTimeInSeconds.x;

        SetActive(-1);
    }

    private void Update()
    {
        _isActive = _splineAnimate.NormalizedTime > 0 && _splineAnimate.NormalizedTime < 1;

        if (!_isPaused)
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

        var splines =
            _airplanes[randomizedIndex].AirplaneType == AirplaneType.Helicopter
                ? _splinesForHelicopter
                : _splinesForPlane;

        var splineIndex = Random.Range(0, splines.Length);
        _splineAnimate.Container = splines[splineIndex];
        _splineAnimate.Restart(true);
    }

    public void OnPauseChanged(bool isPaused)
    {
        _isPaused = isPaused;

        if (_isActive)
        {
            if (isPaused)
            {
                _splineAnimate.Pause();
            }
            else
            {
                _splineAnimate.Play();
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
}
