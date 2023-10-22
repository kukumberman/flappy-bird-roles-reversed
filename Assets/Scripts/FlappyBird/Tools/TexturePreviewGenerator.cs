using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TexturePreviewGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField]
    private Object[] _meshes;

    [SerializeField]
    private string _relativeDirectorySavePath;

    [ContextMenu(nameof(Generate))]
    private void Generate()
    {
        var directoryPath = Path.Combine(Application.dataPath, _relativeDirectorySavePath);

        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        for (int i = 0; i < _meshes.Length; i++)
        {
            var path = Path.Combine(directoryPath, _meshes[i].name + ".png");
            var texture = AssetPreview.GetAssetPreview(_meshes[i]);
            var bytes = texture.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
        }
    }
#endif
}
