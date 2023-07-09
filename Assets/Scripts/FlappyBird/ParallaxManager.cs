using UnityEngine;

public sealed class ParallaxManager : MonoBehaviour
{
    [SerializeField]
    private ParallaxLayerView[] _layers;

    public ParallaxLayerView[] Layers => _layers;

    public void Create(Camera camera)
    {
        foreach (var layer in _layers)
        {
            layer.Create(camera);
        }
    }

    public void DoUpdate()
    {
        foreach (var layer in _layers)
        {
            layer.DoUpdate();
        }
    }
}
