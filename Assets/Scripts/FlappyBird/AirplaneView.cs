using UnityEngine;

public sealed class AirplaneView : MonoBehaviour
{
    [SerializeField]
    private AirplaneType _type;

    [SerializeField]
    private Spinner[] _spinners;

    public AirplaneType AirplaneType => _type;

    public void OnPauseChanged(bool isPaused)
    {
        for (int i = 0, length = _spinners.Length; i < length; i++)
        {
            _spinners[i].enabled = !isPaused;
        }
    }
}
