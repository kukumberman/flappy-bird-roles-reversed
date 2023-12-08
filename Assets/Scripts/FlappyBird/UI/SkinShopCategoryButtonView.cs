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

    [SerializeField]
    private Image _imgSlot;

    public SkinSlotType SlotType => _slotType;

    public Sprite SlotSprite => _imgSlot.sprite;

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
