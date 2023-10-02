using UnityEngine;

public sealed class Spinner : MonoBehaviour
{
    [SerializeField]
    private Vector3 _axis;

    [SerializeField]
    private float _speed;

    private float _elapsedTime;
    private float _angle;

    private void Update()
    {
        _elapsedTime += _speed * Time.deltaTime;
        _angle = _elapsedTime % 360;
        transform.localRotation = Quaternion.AngleAxis(_angle, _axis);
    }
}
