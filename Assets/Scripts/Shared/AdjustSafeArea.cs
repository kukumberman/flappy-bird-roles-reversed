using System.Collections;
using UnityEngine;

public sealed class AdjustSafeArea : MonoBehaviour
{
    [SerializeField]
    private bool _runInverval;

    [SerializeField]
    private int _adjustFrequency;

    private Coroutine _coroutine;

    private void OnEnable()
    {
        if (_runInverval)
        {
            _coroutine = StartCoroutine(AdjustCoroutine());
        }
        else
        {
            Adjust(Screen.safeArea);
        }
    }

    private void OnDisable()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator AdjustCoroutine()
    {
        var wait = new WaitForSeconds(1f / _adjustFrequency);

        var previousArea = Screen.safeArea;

        Adjust(previousArea);

        while (true)
        {
            yield return wait;

            if (previousArea != Screen.safeArea)
            {
                previousArea = Screen.safeArea;
                Adjust(previousArea);
            }
        }
    }

    private void Adjust(Rect safeArea)
    {
        var rectTransform = transform as RectTransform;

        if (rectTransform == null)
        {
            return;
        }

        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
    }
}
