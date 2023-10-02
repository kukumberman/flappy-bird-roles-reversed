using UnityEngine;

public sealed class WobbleRotator : MonoBehaviour
{
    [SerializeField]
    private float _rotateSpeed = 2;

    [SerializeField]
    private float _baseAngle = 0;

    [SerializeField]
    private float _maxAngle = 10;

    private float _elapsedTime = 0;

    private void Update()
    {
        _elapsedTime += _rotateSpeed * Time.deltaTime;
        float angle = _baseAngle + Mathf.Sin(_elapsedTime) * _maxAngle;

        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
