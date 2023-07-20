using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public sealed class AirplaneManager : MonoBehaviour
{
    [SerializeField]
    private SplineAnimate _airplane;

    [SerializeField]
    private SplineContainer _spline;

    private IEnumerator Start()
    {
        //Dima:
        //m_PlayOnAwake is actually lives in Start method, it overwrites m_Playing
        //so its needed to add delay or change script execution order to play
        _airplane.Container = _spline;
        yield return null;
        Play();
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    private void Play()
    {
        _airplane.Restart(true);
    }
}
