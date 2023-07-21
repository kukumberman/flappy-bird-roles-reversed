using System.Collections.Generic;
using UnityEngine;

public sealed class ParallaxLayerView : MonoBehaviour
{
    [SerializeField]
    private float _speed;

    [SerializeField]
    private float _horizontalGapSize;

    [SerializeField]
    private GameObject[] _prefabs;

    [SerializeField]
    [Range(0, 1)]
    private float _heightRange01;

    [SerializeField]
    private Vector2 _randomizedScale;

    [SerializeField]
    private Vector2 _randomizedHeight;

    private int _lastRandomizedIndex;

    private List<GameObject> _objects = new();

    private BoundsManager _boundsManager;

    public BoundsManager Bounds => _boundsManager;

    private void OnDrawGizmos()
    {
        if (_boundsManager != null)
        {
            _boundsManager.DrawGizmo();
        }
    }

    public void SetSpeed(float speed)
    {
        _speed = speed;
    }

    public void Create(Camera camera)
    {
        _boundsManager = new BoundsManager(camera, transform.position.z);

        _boundsManager.CalculateBounds();

        var count = Mathf.CeilToInt(_boundsManager.Width / _horizontalGapSize) + 1;

        count *= 2;

        if (count < 5)
        {
            count = 5;
        }

        for (int i = 0; i < count; i++)
        {
            SpawnNextRandomObject();
        }

        Debug.Log($"{transform.name}: {count}");
    }

    public void DoUpdate()
    {
        _boundsManager.CalculateBounds();

        for (int i = 0, length = _objects.Count; i < length; i++)
        {
            _objects[i].transform.position += _speed * Time.deltaTime * Vector3.right;
        }

        RemoveIfNeeded();
    }

    public float GetHeightLevel()
    {
        return Mathf.Lerp(_boundsManager.BottomRight.y, _boundsManager.TopLeft.y, _heightRange01);
    }

    private void RemoveIfNeeded()
    {
        var removedCount = 0;

        var leftBound = _boundsManager.TopLeft.x;

        for (int i = _objects.Count - 1; i >= 0; i--)
        {
            var instance = _objects[i];

            if (instance.transform.position.x + _horizontalGapSize < leftBound)
            {
                Destroy(instance.gameObject);
                _objects.RemoveAt(i);

                removedCount++;
            }
        }

        for (int i = 0; i < removedCount; i++)
        {
            SpawnNextRandomObject();
        }
    }

    private void SpawnNextRandomObject()
    {
        var randomizedIndex = Random.Range(0, _prefabs.Length);
        if (_lastRandomizedIndex == randomizedIndex)
        {
            randomizedIndex = (randomizedIndex + 1) % _prefabs.Length;
        }
        _lastRandomizedIndex = randomizedIndex;

        var prefab = _prefabs[_lastRandomizedIndex];

        var position = GetNextSpawnPointForObject();
        var instance = Instantiate(prefab, position, Quaternion.identity, transform);
        instance.transform.localScale =
            Random.Range(_randomizedScale.x, _randomizedScale.y) * Vector3.one;

        _objects.Add(instance);
    }

    private Vector3 GetNextSpawnPointForObject()
    {
        var heightOffset = Random.Range(_randomizedHeight.x, _randomizedHeight.y);
        var y = GetHeightLevel();

        if (_objects.Count > 0)
        {
            var lastObjectPos = _objects[_objects.Count - 1].transform.position;
            var gapOffset = Vector3.right * _horizontalGapSize;
            var pos = lastObjectPos + gapOffset;
            pos.y = y + heightOffset;
            return pos;
        }

        var left = _boundsManager.TopLeft;
        left.y = y + heightOffset;
        return left;
    }
}
