using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public sealed class GradientColorBehaviour : MonoBehaviour
{
    public UnityEvent<Color> OnColorChanged;

    [SerializeField]
    private float _speed;

    [SerializeField]
    private float _updateCountPerSecond;

    private float _progress01;

    private Coroutine _coroutine;

    private void OnEnable()
    {
        _coroutine = StartCoroutine(MyCoroutine());
    }

    private void OnDisable()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private void Update()
    {
        _progress01 += _speed * Time.deltaTime;
        _progress01 %= 1;
    }

    private IEnumerator MyCoroutine()
    {
        while (true)
        {
            var color = Color.HSVToRGB(_progress01, 1, 1);

            OnColorChanged.Invoke(color);

            yield return new WaitForSeconds(1f / _updateCountPerSecond);
        }
    }
}
