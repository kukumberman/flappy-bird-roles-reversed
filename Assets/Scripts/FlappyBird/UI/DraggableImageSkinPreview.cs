using UnityEngine;
using UnityEngine.EventSystems;

public sealed class DraggableImageSkinPreview
    : MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler
{
    [SerializeField]
    private Transform _target;

    [SerializeField]
    private float _sensitivity = 1;

    [SerializeField]
    private bool _smoothnessEnabled;

    [SerializeField]
    private float _smoothness01 = 0.2f;

    [SerializeField]
    private bool _autoRotationEnabled;

    [SerializeField]
    private float _autoRotationSpeed = 1;

    [SerializeField]
    private float _timeToAutoRotation = 2f;

    [SerializeField]
    private int _stepAngle = 45;

    private bool _isDragging = false;
    private Vector3 _clickedPosition;
    private float _difference;
    private float _previousDifference;
    private float _targetAngle;
    private float _angle;
    private float _timerAutoRotation;

    public bool AutoRotate
    {
        get => _autoRotationEnabled;
        set => _autoRotationEnabled = value;
    }

    private void Update()
    {
        if (_target == null)
        {
            return;
        }

        if (_isDragging)
        {
            _difference = _previousDifference + Input.mousePosition.x - _clickedPosition.x;
            _targetAngle = _difference * _sensitivity;
        }

        if (_smoothnessEnabled)
        {
            _angle = Mathf.Lerp(_angle, _targetAngle, _smoothness01 * 50 * Time.deltaTime);
        }
        else
        {
            _angle = _targetAngle;
        }

        HandleAutoRotation();

        _target.rotation = Quaternion.AngleAxis(-_angle, Vector3.up);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isDragging = true;
        _clickedPosition = Input.mousePosition;
        _previousDifference = _targetAngle;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;
        _previousDifference = _difference;
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    private void HandleAutoRotation()
    {
        if (_autoRotationEnabled && !_isDragging)
        {
            if (Mathf.Abs(_angle - _targetAngle) < 1e-1)
            {
                _timerAutoRotation -= Time.deltaTime;
                _timerAutoRotation = Mathf.Max(0, _timerAutoRotation);
            }
            else
            {
                _timerAutoRotation = _timeToAutoRotation;
            }

            if (_timerAutoRotation == 0)
            {
                _angle += _autoRotationSpeed * Time.deltaTime;
                _targetAngle = _angle;
            }
        }
    }

    public void RotateStepInDirection(int direction)
    {
        if (_isDragging)
        {
            return;
        }

        if (direction == 0)
        {
            return;
        }

        var dir = Mathf.Sign(direction);

        _targetAngle += dir * _stepAngle;

        _previousDifference = _targetAngle;
    }
}
