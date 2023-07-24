using UnityEngine;

public sealed class PipeBodyView : MonoBehaviour
{
    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private BoxCollider2D _boxCollider;

    public void SetMaterial(Material material)
    {
        _meshRenderer.material = material;
    }

    public Vector3 GetBoundPoint()
    {
        var point = _boxCollider.transform.position + (Vector3)_boxCollider.offset;
        point.y += Mathf.Sign(_boxCollider.offset.y) * _boxCollider.size.y * 0.5f;
        return point;
    }

    public Vector3 GetInnerBoundPoint()
    {
        var point = _boxCollider.transform.position + (Vector3)_boxCollider.offset;
        point.y -= Mathf.Sign(_boxCollider.offset.y) * _boxCollider.size.y * 0.5f;
        return point;
    }

    public void Rotate(float angle)
    {
        var angles = _meshRenderer.transform.eulerAngles;
        angles.y = angle;
        _meshRenderer.transform.eulerAngles = angles;
    }

    private void OnDrawGizmos()
    {
        if (_boxCollider != null)
        {
            var point = GetBoundPoint();
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(point, 0.5f);

            var point2 = GetInnerBoundPoint();
            Gizmos.color = Color.black;
            Gizmos.DrawWireSphere(point2, 0.5f);
        }
    }
}
