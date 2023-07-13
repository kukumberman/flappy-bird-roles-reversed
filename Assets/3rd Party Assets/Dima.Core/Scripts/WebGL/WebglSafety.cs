using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using Newtonsoft.Json.Linq;

public sealed class WebglSafety : MonoBehaviour
{
#if UNITY_WEBGL
    [DllImport("__Internal")]
    private static extern string GetWindowLocationAsJson();
#endif

    [SerializeField]
    private UnityEvent OnValidated;

    [TextArea(5, 10)]
    [SerializeField]
    private string _testJson;

    [SerializeField]
    private bool _isValid;

    private void Start()
    {
#if !UNITY_WEBGL
        OnValidated.Invoke();
        return;
#else
        Validate();

        if (_isValid)
        {
            OnValidated.Invoke();
        }
#endif
    }

    [ContextMenu(nameof(Validate))]
    private void Validate()
    {
        _isValid = false;

        var json = GetAppropriateJson();

        var jsonObject = JObject.Parse(json);

        var validators = GetComponents<IWebglLocationValidator>();

        foreach (var validator in validators)
        {
            _isValid |= validator.Validate(jsonObject);
        }
    }

    private string GetAppropriateJson()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return GetWindowLocationAsJson();
#else
        return _testJson;
#endif
    }
}
