using Project.Enums;
using UnityEngine;

public sealed class InputManager
{
    public InputType InputType;

    private Vector3 _mousePosition;

    private bool _isDragging;
    private Vector3 _clickedPosition;
    private Vector3 _releasedPosition;

    public float Sensitivity = 3;

    public InputManager()
    {
        Reset();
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

    private void HandlePointerDrag()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            _clickedPosition = Input.mousePosition;
            _isDragging = true;
        }
        else if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            _releasedPosition = _mousePosition;
            _isDragging = false;
        }

        if (_isDragging)
        {
            var offset = Input.mousePosition.y - _clickedPosition.y;
            _mousePosition.y = _releasedPosition.y + offset * Sensitivity;
        }
    }

    public Vector3 GetMousePosition()
    {
        return _mousePosition;
    }
}
