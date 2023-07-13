using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

public sealed class WebglAncestorOriginValidator : MonoBehaviour, IWebglLocationValidator
{
    [SerializeField]
    private int _index;

    [SerializeField]
    private List<string> _allowedOrigins = new();

    public bool Validate(JObject jsonObject)
    {
        if (!jsonObject.TryGetValue("ancestorOrigins", out var ancestorOriginsToken))
        {
            // https://developer.mozilla.org/en-US/docs/Web/API/Location/ancestorOrigins
            // not supported in Firefox
            // allow user to play in this case
            return true;
        }

        var ancestorOrigins = ancestorOriginsToken.ToObject<JObject>();

        var indexAsKey = _index.ToString();

        if (ancestorOrigins.TryGetValue(indexAsKey, out var originToken))
        {
            var origin = originToken.ToObject<string>();

            if (_allowedOrigins.Contains(origin))
            {
                return true;
            }
        }

        return false;
    }
}
