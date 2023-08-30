using Kukumberman.UnityRemoteInput;
using UnityEngine;

public sealed class CustomInputStrategy : IInputStrategy
{
    private readonly CustomInput _customInput;

    public CustomInputStrategy(CustomInput customInput)
    {
        _customInput = customInput;
    }

    public bool GetKeyDown()
    {
        return _customInput.GetMouseButtonDown(0);
    }

    public bool GetKeyUp()
    {
        return _customInput.GetMouseButtonUp(0);
    }

    public Vector3 MousePosition()
    {
        return _customInput.mousePosition;
    }
}
