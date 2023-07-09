using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Events;
using Newtonsoft.Json.Linq;
using System.Text;

public sealed class IpAddressValidator : MonoBehaviour
{
    [SerializeField]
    private UnityEvent OnValidated;

    [SerializeField]
    private bool _allowOnProtocolError;

    [SerializeField]
    private bool _allowOnConnectionError;

    [SerializeField]
    private List<string> _blackListedCountries;

    [SerializeField]
    private List<string> _debugBlackListedCountries;

    private void Start()
    {
        if (Debug.isDebugBuild)
        {
            _blackListedCountries.AddRange(_debugBlackListedCountries);
        }

        StartCoroutine(DoRequest());
    }

    private IEnumerator DoRequest()
    {
        // "http://ip-api.com/json"
        var url = Encoding.UTF8.GetString(Convert.FromBase64String("aHR0cDovL2lwLWFwaS5jb20vanNvbg=="));

        // "https://api.country.is/"
        url = Encoding.UTF8.GetString(Convert.FromBase64String("aHR0cHM6Ly9hcGkuY291bnRyeS5pcy8="));

        using (var request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var json = request.downloadHandler.text;

                if (Debug.isDebugBuild)
                {
                    Debug.Log(json);
                }

                var allowed = Validate(json);
                
                if (allowed)
                {
                    OnValidated.Invoke();
                }
                else
                {
                    Debug.LogWarning("Validation failed");
                }
            }
            else
            {
                Debug.Log(request.result);
                Debug.Log(request.error);
                Debug.Log(request.downloadHandler.text);

                if (request.result == UnityWebRequest.Result.ProtocolError && _allowOnProtocolError)
                {
                    OnValidated.Invoke();
                }

                if (request.result == UnityWebRequest.Result.ConnectionError && _allowOnConnectionError)
                {
                    OnValidated.Invoke();
                }
            }
        }
    }

    private bool Validate(string json)
    {
        var jsonObject = JObject.Parse(json);

        if (!jsonObject.TryGetValue("country", out var countryToken))
        {
            return false;
        }

        var countryName = countryToken.ToObject<string>();

        if (_blackListedCountries.Contains(countryName))
        {
            return false;
        }

        return true;
    }
}
