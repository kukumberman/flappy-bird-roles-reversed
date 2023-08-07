using UnityEngine;

public sealed class FingerPointerView : MonoBehaviour
{
    [SerializeField]
    private RectTransform _temporaryTarget;

    public void AttachTo(RectTransform target)
    {
        var self = transform as RectTransform;
        self.position = target.position;
    }

#if UNITY_EDITOR
    [EasyButtons.Button]
    private void AttachToTemporary()
    {
        AttachTo(_temporaryTarget);
    }
#endif
}
