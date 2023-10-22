using UnityEngine;

public sealed class BirdSkinPreview : MonoBehaviour
{
    [SerializeField]
    private Transform _headSlot;

    [SerializeField]
    private Transform _faceSlot;

    [SerializeField]
    private Transform _eyesSlot;

    [SerializeField]
    private GameObject[] _headContentToHide;

    public void ApplySkin(SkinScriptableObject skin, SkinSlotType slot)
    {
        var container = GetSlotContainer(slot);

        DestroyExistingSkin(container);

        if (slot == SkinSlotType.Head)
        {
            var active = skin == null;
            for (int i = 0; i < _headContentToHide.Length; i++)
            {
                _headContentToHide[i].SetActive(active);
            }
        }

        if (skin == null)
        {
            return;
        }

        var instance = Instantiate(skin.Prefab, container);
        instance.layer = container.gameObject.layer;
        instance.transform.localPosition = Vector3.zero;

        var renderer = instance.GetComponent<MeshRenderer>();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    private Transform GetSlotContainer(SkinSlotType slot)
    {
        if (slot == SkinSlotType.Eyes)
        {
            return _eyesSlot;
        }

        if (slot == SkinSlotType.Face)
        {
            return _faceSlot;
        }

        if (slot == SkinSlotType.Head)
        {
            return _headSlot;
        }

        return null;
    }

    private void DestroyExistingSkin(Transform container)
    {
        if (container.childCount > 0)
        {
            var existingSkin = container.GetChild(0).gameObject;
            Destroy(existingSkin);
        }
    }
}
