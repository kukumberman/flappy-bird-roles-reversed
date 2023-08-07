using Project.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TouchPhase = UnityEngine.TouchPhase;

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
    public event Action OnInputTypeChanged;

    public InputType InputType { get; set; }
    public MouseInputType MouseInputType { get; set; }

    private Vector3 _mousePosition;

    private bool _isDragging;
    private Vector3 _clickedPosition;
    private Vector3 _releasedPosition;

    private IInputStrategy _inputStrategy = null;

    private const float _dragSensitivity = 3;
    private const float _verticalAxisSensitivity = 0.25f;

    private InputControls _inputControls;

    private List<ButtonControl> _keyboardControls = new();
    private List<ButtonControl> _gamepadControls = new();

    private float _verticalAxisRaw;

    public float VerticalAxis => _verticalAxisRaw * _verticalAxisSensitivity;

    public InputManager()
    {
        _inputControls = new InputControls();
        _inputControls.Enable();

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

    public void DetectInput()
    {
        if (InputType == InputType.KeyboardOrGamepad && MouseInputDetectedThisFrame())
        {
            InputType = InputType.Mouse;
            OnInputTypeChanged.SafeInvoke();
        }
        else if (
            InputType == InputType.Mouse
            && (KeyboardInputDetectedThisFrame() || GamepadInputDetectedThisFrame())
        )
        {
            InputType = InputType.KeyboardOrGamepad;
            OnInputTypeChanged.SafeInvoke();
        }
    }

    public void DoUpdate()
    {
        _verticalAxisRaw = _inputControls.Newactionmap.VerticalMovement.ReadValue<float>();

        if (MouseInputType == MouseInputType.MousePosition)
        {
            _mousePosition = Input.mousePosition;
        }
        else if (MouseInputType == MouseInputType.PointerDrag)
        {
            HandlePointerDrag();
        }
        else
        {
            // unknown
        }
    }

    public bool PauseButtonPressedThisFrame()
    {
#if UNITY_ANDROID
        return Input.GetKeyDown(KeyCode.Escape);
#else
        return _inputControls.Newactionmap.Pause.WasPressedThisFrame();
#endif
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
            _mousePosition.y = _releasedPosition.y + offset * _dragSensitivity;
        }
    }

    public Vector3 GetMousePosition()
    {
        return _mousePosition;
    }

    private IInputStrategy SetupInputStrategy()
    {
        // Dima: todo try touch on android platform if bug is present?
        return new MouseInputStrategy();
    }

    private bool MouseInputDetectedThisFrame()
    {
        return Mouse.current.rightButton.wasPressedThisFrame;
    }

    private bool KeyboardInputDetectedThisFrame()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return false;
        }

        if (!keyboard.enabled)
        {
            return false;
        }

        _keyboardControls.Clear();
        _keyboardControls.Add(keyboard.spaceKey);

        for (int i = 0, length = _keyboardControls.Count; i < length; i++)
        {
            if (_keyboardControls[i].wasPressedThisFrame)
            {
                return true;
            }
        }

        return false;
    }

    private bool GamepadInputDetectedThisFrame()
    {
        var gamepad = Gamepad.current;

        if (gamepad == null)
        {
            return false;
        }

        if (!gamepad.enabled)
        {
            return false;
        }

        _gamepadControls.Clear();
        _gamepadControls.Add(gamepad.startButton);
        _gamepadControls.Add(gamepad.selectButton);

        for (int i = 0, length = _gamepadControls.Count; i < length; i++)
        {
            if (_gamepadControls[i].wasPressedThisFrame)
            {
                return true;
            }
        }

        return false;
    }
}
