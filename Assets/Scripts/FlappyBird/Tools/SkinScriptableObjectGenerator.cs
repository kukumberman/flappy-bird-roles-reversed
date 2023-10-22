using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public sealed class SkinScriptableObjectGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField]
    private Sprite[] _sprites;

    [SerializeField]
    private GameObject[] _prefabs;

    [SerializeField]
    private string _relativePathFormat;

    [ContextMenu(nameof(Generate))]
    private void Generate()
    {
        if (_sprites.Length != _prefabs.Length)
        {
            throw new System.Exception();
        }

        for (int i = 0; i < _sprites.Length; i++)
        {
            var skin = ScriptableObject.CreateInstance<SkinScriptableObject>();
            skin.Id = _sprites[i].name;
            skin.Sprite = _sprites[i];
            skin.Prefab = _prefabs[i];

            var name = string.Format(_relativePathFormat, $"[SkinScriptableObject] {skin.Id}");

            AssetDatabase.CreateAsset(skin, name);
        }
    }
#endif
}
