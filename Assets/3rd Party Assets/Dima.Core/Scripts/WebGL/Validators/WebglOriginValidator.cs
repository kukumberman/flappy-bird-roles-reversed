using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

public sealed class WebglOriginValidator : MonoBehaviour, IWebglLocationValidator
{
    [SerializeField]
    private List<string> _allowedOrigins = new();

    public bool Validate(JObject jsonObject)
    {
        if (jsonObject.TryGetValue("origin", out var hrefToken))
        {
            var href = hrefToken.ToObject<string>();

            if (_allowedOrigins.Contains(href))
            {
                return true;
            }
        }

        return false;
    }
}
