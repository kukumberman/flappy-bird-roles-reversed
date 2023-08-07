using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class GamepadManager : MonoBehaviour
{
    [Header("Test values")]
    [SerializeField]
    private float _vibroFrequency;

    [SerializeField]
    private float _vibroDuration;

    private Coroutine _vibroCoroutine;

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    private void Vibrate()
    {
        Vibrate(_vibroFrequency, _vibroDuration);
    }

    public void Vibrate(float frequency01, float duration)
    {
        if (_vibroCoroutine != null)
        {
            StopCoroutine(_vibroCoroutine);
            _vibroCoroutine = null;
        }

        _vibroCoroutine = StartCoroutine(VibrateCoroutine(frequency01, duration));
    }

    private IEnumerator VibrateCoroutine(float frequency01, float duration)
    {
        var gamepad = Gamepad.current;

        if (gamepad == null)
        {
            yield break;
        }

        gamepad.ResetHaptics();
        gamepad.SetMotorSpeeds(frequency01, frequency01);

        yield return new WaitForSeconds(duration);

        gamepad.ResetHaptics();
    }
}
