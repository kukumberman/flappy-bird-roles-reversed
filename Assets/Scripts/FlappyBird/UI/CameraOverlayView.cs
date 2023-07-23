using System;
using System.Collections;
using UnityEngine;
using Text = TMPro.TextMeshProUGUI;

public class CameraOverlayView : MonoBehaviour
{
    [SerializeField]
    private Text _txtElapsedTime;

    [SerializeField]
    private int _refreshRate;

    [SerializeField]
    private float _speed;

    [SerializeField]
    private float _elapsedTime;

    private IEnumerator Start()
    {
        while (true)
        {
            var ts = TimeSpan.FromSeconds(_elapsedTime);
            var text = ts.ToString("hh':'mm':'ss':'ff");
            _txtElapsedTime.text = text;

            yield return new WaitForSeconds(1f / _refreshRate);
        }
    }

    private void Update()
    {
        _elapsedTime += _speed * Time.deltaTime;

        if (_elapsedTime <= 0)
        {
            _elapsedTime = 0;
        }
    }
}
