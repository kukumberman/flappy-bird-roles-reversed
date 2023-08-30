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

    public float Sensitivity = 3;

    public InputManager()
    {
        Reset();

        _inputStrategy = SetupInputStrategy();
    }

    public void Reset()
    {
        _mousePosition.y = Screen.height * 0.5f;
        _isDragging = false;
    }

    public void DoUpdate()
    {
        if (InputType == InputType.MousePosition)
        {
            _mousePosition = _inputStrategy.MousePosition();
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
            _mousePosition.y = _releasedPosition.y + offset * Sensitivity;
        }
    }

    public Vector3 GetMousePosition()
    {
        return _mousePosition;
    }

    private IInputStrategy SetupInputStrategy()
    {
        // ensure that object exists and it is active to use remote input
        var remoteInputListener =
            Object.FindObjectOfType<Kukumberman.UnityRemoteInput.RemoteInputMessageListener>();

        if (remoteInputListener != null)
        {
            var customInput = Object.FindObjectOfType<Kukumberman.UnityRemoteInput.CustomInput>();
            if (customInput != null)
            {
                return new CustomInputStrategy(customInput);
            }
        }

        // Dima: todo try touch on android platform if bug is present?
        return new MouseInputStrategy();
    }
}
