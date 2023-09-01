using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class SkinShopCategoryButtonView : MonoBehaviour
{
    public event Action<SkinSlotType> OnButtonClicked;

    [SerializeField]
    private Button _btn;

    [SerializeField]
    private SkinSlotType _slotType;

    private void OnEnable()
    {
        _btn.onClick.AddListener(ButtonClickHandler);
    }

    private void OnDisable()
    {
        _btn.onClick.RemoveListener(ButtonClickHandler);
    }

    private void ButtonClickHandler()
    {
        OnButtonClicked.SafeInvoke(_slotType);
    }
}
