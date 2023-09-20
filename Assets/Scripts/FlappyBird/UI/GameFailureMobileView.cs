using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameFailureMobileView : MonoBehaviour
{
    public event Action OnAdvButtonClicked;

    [SerializeField]
    private RectTransform _panelContent;

    [SerializeField]
    private int _heightWithExtraLifeAdvPopup;

    [SerializeField]
    private int _heightWithExtraLife;

    [SerializeField]
    private int _heightWithoutExtraLife;

    [SerializeField]
    private Button _btnAdv;

    [SerializeField]
    private Button _btnContinue;

    private void OnEnable()
    {
        _btnAdv.onClick.AddListener(ButtonAdvClickHandler);
        _btnContinue.onClick.AddListener(ButtonAdvClickHandler);
    }

    private void OnDisable()
    {
        _btnAdv.onClick.RemoveListener(ButtonAdvClickHandler);
        _btnContinue.onClick.RemoveListener(ButtonAdvClickHandler);
    }

    private void ButtonAdvClickHandler()
    {
        Show(false);
        OnAdvButtonClicked.SafeInvoke();
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
#endif
    public void Show(bool active, bool popup = false)
    {
        var sizeDelta = _panelContent.sizeDelta;
        sizeDelta.y = active
            ? (popup ? _heightWithExtraLifeAdvPopup : _heightWithExtraLife)
            : _heightWithoutExtraLife;
        _panelContent.sizeDelta = sizeDelta;

        if (!active)
        {
            _btnAdv.gameObject.SetActive(false);
            _btnContinue.gameObject.SetActive(false);
        }
    }

    public void ShowAsAdvertisement()
    {
        _btnAdv.gameObject.SetActive(true);
        _btnContinue.gameObject.SetActive(false);
    }

    public void ShowAsFree()
    {
        _btnAdv.gameObject.SetActive(false);
        _btnContinue.gameObject.SetActive(true);
    }
}
