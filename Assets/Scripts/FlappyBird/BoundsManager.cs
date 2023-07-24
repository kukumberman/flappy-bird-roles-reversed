using UnityEngine;

public sealed class BoundsManager
{
    private readonly float _depth;
    private readonly Camera _camera;
    private readonly Plane _plane;

    private Vector3 _topLeft;
    private Vector3 _bottomRight;

    public float Left => _topLeft.x;
    public float Right => _bottomRight.x;
    public float Top => _topLeft.y;
    public float Bottom => _bottomRight.y;
    public float Depth => _depth;

    public float Width => _bottomRight.x - _topLeft.x;

    public float Height => _topLeft.y - _bottomRight.y;

    public BoundsManager(Camera camera, float depth)
    {
        _depth = depth;
        _camera = camera;
        _plane = new Plane(Vector3.forward, new Vector3(0, 0, depth));
    }

    public void CalculateBounds()
    {
        _topLeft = ScreenToWorldPosition(new Vector3(0, Screen.height, 0));
        _bottomRight = ScreenToWorldPosition(new Vector3(Screen.width, 0, 0));
    }

    public Vector3 ScreenToWorldPosition(Vector3 screenPosition)
    {
        var ray = _camera.ScreenPointToRay(screenPosition);
        if (_plane.Raycast(ray, out var distance))
        {
            var point = ray.GetPoint(distance);
            return point;
        }

        return Vector3.zero;
    }

    public void DrawGizmo()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_topLeft, 1);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_bottomRight, 1);

        Gizmos.color = Color.black;

        var topRight = new Vector3(_bottomRight.x, _topLeft.y, _topLeft.z);
        var bottomLeft = new Vector3(_topLeft.x, _bottomRight.y, _topLeft.z);

        Gizmos.DrawLine(_topLeft, topRight);
        Gizmos.DrawLine(topRight, _bottomRight);
        Gizmos.DrawLine(_bottomRight, bottomLeft);
        Gizmos.DrawLine(bottomLeft, _topLeft);
    }
}
