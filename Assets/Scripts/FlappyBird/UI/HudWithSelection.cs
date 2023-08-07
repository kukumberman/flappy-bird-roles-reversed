using Project.Enums;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class HudWithSelection : MonoBehaviour
{
    [SerializeField]
    private FingerPointerView _fingerPointer;

    [SerializeField]
    private GameObject _selectedAtStart;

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

    public void DoReset()
    {
        EventSystem.current.SetSelectedGameObject(_selectedAtStart);
        OnChanged(_selectedAtStart);
    }

    public void SetActive(bool active)
    {
        _fingerPointer.gameObject.SetActive(active);
    }

    private IEnumerator MyCoroutine()
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;

        while (true)
        {
            var current = EventSystem.current.currentSelectedGameObject;

            if (current != selected)
            {
                OnChanged(current);
                selected = current;
            }

            yield return null;
        }
    }

    private void OnChanged(GameObject go)
    {
        _fingerPointer.AttachTo(go.transform as RectTransform);
    }

    public static void UpdateHudView(GameObject obj, InputType inputType)
    {
        var hudWithSelection = obj.GetComponent<HudWithSelection>();

        if (hudWithSelection != null)
        {
            var active = inputType == InputType.KeyboardOrGamepad;

            if (active)
            {
                hudWithSelection.DoReset();
            }

            hudWithSelection.SetActive(active);
        }
    }
}
