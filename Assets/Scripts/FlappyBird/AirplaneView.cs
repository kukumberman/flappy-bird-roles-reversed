using System.Collections.Generic;
using UnityEngine;

public sealed class AirplaneView : MonoBehaviour
{
    [SerializeField]
    private AirplaneType _type;

    [SerializeField]
    private Spinner[] _spinners;

    [SerializeField]
    private ParticleSystem[] _particles;

    [SerializeField]
    private TrailRenderer[] _trails;

    private Dictionary<TrailRenderer, float> _trailCachedTimeMap = new();

    public AirplaneType AirplaneType => _type;

    public void OnPauseChanged(bool isPaused)
    {
        for (int i = 0, length = _spinners.Length; i < length; i++)
        {
            _spinners[i].enabled = !isPaused;
        }

        for (int i = 0, length = _particles.Length; i < length; i++)
        {
            if (isPaused)
            {
                _particles[i].Pause(true);
            }
            else
            {
                _particles[i].Play(true);
            }
        }

        if (isPaused)
        {
            CacheTrailTime();

            for (int i = 0, length = _trails.Length; i < length; i++)
            {
                _trails[i].time = Mathf.Infinity;
            }
        }
        else
        {
            // Dima: unpause is not working, it clears immediately
            for (int i = 0, length = _trails.Length; i < length; i++)
            {
                _trails[i].time = _trailCachedTimeMap[_trails[i]];
            }
        }
    }

    private void CacheTrailTime()
    {
        for (int i = 0, length = _trails.Length; i < length; i++)
        {
            _trailCachedTimeMap[_trails[i]] = _trails[i].time;
        }
    }
}
