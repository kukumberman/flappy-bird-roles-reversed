using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

public sealed class WebglHrefValidator : MonoBehaviour, IWebglLocationValidator
{
    [SerializeField]
    private List<string> _allowedHrefs = new();

    public bool Validate(JObject jsonObject)
    {
        if (jsonObject.TryGetValue("href", out var hrefToken))
        {
            var href = hrefToken.ToObject<string>();
            
            if (_allowedHrefs.Contains(href))
            {
                return true;
            }
        }

        return false;
    }
}
