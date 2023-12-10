using Project.Enums;
using UnityEngine;

public interface IInputStrategy
{
    bool GetKeyDown();

    bool GetKeyUp();

    Vector3 MousePosition();
}

public sealed class MouseInputStrategy : IInputStrategy
{
    public bool GetKeyDown()
    {
        return Input.GetKeyDown(KeyCode.Mouse0);
    }

    public bool GetKeyUp()
    {
        return Input.GetKeyUp(KeyCode.Mouse0);
    }

    public Vector3 MousePosition()
    {
        return Input.mousePosition;
    }
}

public sealed class TouchInputStrategy : IInputStrategy
{
    public bool GetKeyDown()
    {
        if (Input.touchCount == 1)
        {
            return Input.GetTouch(0).phase == TouchPhase.Began;
        }

        return false;
    }

    public bool GetKeyUp()
    {
        if (Input.touchCount == 1)
        {
            return Input.GetTouch(0).phase == TouchPhase.Ended;
        }

        return false;
    }

    public Vector3 MousePosition()
    {
        if (Input.touchCount == 1)
        {
            return Input.GetTouch(0).position;
        }

        return Vector3.zero;
    }
}

public sealed class InputManager
{
    public InputType InputType;

    private Vector3 _mousePosition;

    private bool _isDragging;
    private Vector3 _clickedPosition;
    private Vector3 _releasedPosition;

    private IInputStrategy _inputStrategy = null;

    private float _sensitivity = 3;

    private readonly float _minSensitivity;
    private readonly float _maxSensitivity;

    public InputManager(float minSensitivity, float maxSensitivity)
    {
        _minSensitivity = minSensitivity;
        _maxSensitivity = maxSensitivity;

        Reset();

        _inputStrategy = SetupInputStrategy();
    }

    public void Reset()
    {
        _mousePosition.y = Screen.height * 0.5f;
        _clickedPosition.y = _mousePosition.y;
        _releasedPosition.y = _mousePosition.y;
        _isDragging = false;
    }

    public void OverridePosition(Vector3 position)
    {
        _mousePosition = position;
        _clickedPosition = position;
        _releasedPosition = position;
    }

    public void DoUpdate()
    {
        if (InputType == InputType.MousePosition)
        {
            _mousePosition = Input.mousePosition;
        }
        else if (InputType == InputType.PointerDrag)
        {
            HandlePointerDrag();
        }
        else
        {
            // unknown
        }
    }

    public bool BackButtonPressedThisFrame()
    {
        return Input.GetKeyDown(KeyCode.Escape);
    }

    private void HandlePointerDrag()
    {
        if (_inputStrategy.GetKeyDown())
        {
            _clickedPosition = _inputStrategy.MousePosition();
            _isDragging = true;
        }
        else if (_inputStrategy.GetKeyUp())
        {
            _releasedPosition = _mousePosition;
            _isDragging = false;
        }

        if (_isDragging)
        {
            var offset = _inputStrategy.MousePosition().y - _clickedPosition.y;
            _mousePosition.y = _releasedPosition.y + offset * _sensitivity;
        }
    }

    public Vector3 GetMousePosition()
    {
        return _mousePosition;
    }

    public void SetSensitivity01(float value01)
    {
        value01 = Mathf.Clamp01(value01);
        _sensitivity = Mathf.Lerp(_minSensitivity, _maxSensitivity, value01);
    }

    private IInputStrategy SetupInputStrategy()
    {
        // Dima: todo try touch on android platform if bug is present?
        return new MouseInputStrategy();
    }
}
