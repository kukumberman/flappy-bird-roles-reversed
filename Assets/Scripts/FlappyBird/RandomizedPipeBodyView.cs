using UnityEngine;

public sealed class RandomizedPipeBodyView : MonoBehaviour
{
    [SerializeField]
    private MeshFilter _meshFilter;

    [SerializeField]
    private Mesh[] _meshes;

    private void Awake()
    {
        var randomIndex = Random.Range(0, _meshes.Length);
        _meshFilter.mesh = _meshes[randomIndex];
    }
}
