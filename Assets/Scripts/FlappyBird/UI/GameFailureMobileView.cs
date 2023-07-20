using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameFailureMobileView : MonoBehaviour
{
    public event Action OnAdvButtonClicked;

    [SerializeField]
    private RectTransform _panelContent;

    [SerializeField]
    private int _heightWithAdv;

    [SerializeField]
    private int _heightWithoutAdv;

    [SerializeField]
    private Button _btnAdv;

    private void OnEnable()
    {
        _btnAdv.onClick.AddListener(ButtonAdvClickHandler);
    }

    private void OnDisable()
    {
        _btnAdv.onClick.RemoveListener(ButtonAdvClickHandler);
    }

    private void ButtonAdvClickHandler()
    {
        OnAdvButtonClicked.SafeInvoke();
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif

    public void Show(bool active)
    {
        var sizeDelta = _panelContent.sizeDelta;
        sizeDelta.y = active ? _heightWithAdv : _heightWithoutAdv;
        _panelContent.sizeDelta = sizeDelta;

        _btnAdv.gameObject.SetActive(active);
    }
}
