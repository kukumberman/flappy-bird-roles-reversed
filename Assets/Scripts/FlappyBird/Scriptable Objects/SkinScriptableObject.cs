using UnityEngine;

[CreateAssetMenu(fileName = "Skin ScriptableObject", menuName = "SO/Skin")]
public sealed class SkinScriptableObject : ScriptableObject
{
    public string Id;
    public Sprite Sprite;
    public GameObject Prefab;
    public CurrencyItem Price;
}
