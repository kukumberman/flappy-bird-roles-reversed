using System.Collections.Generic;
using Game.Core;
using Game.UI;
using Injection;
using Project.Config;
using UnityEngine;

public sealed class PipeManager
{
    [Inject]
    private GameView _gameView;

    [Inject]
    private LevelView _levelView;

    [Inject]
    private Timer _timer;

    [Inject]
    private ProjectGameConfig _gameConfig;

    private Camera _camera;

    private Vector3 _left;
    private Vector3 _right;

    private List<GameObject> _pipes = new();

    public void Initialize()
    {
        _camera = _gameView.Camera;
        _timer.DRAW_GIZMOS += Timer_DRAW_GIZMOS;

        RecalculateBounds();

        for (int i = 0; i < 3; i++)
        {
            var pipePrefab = _levelView.PipePrefabs[0];
            var pos = GetNextSpawnPointForPipe();
            var pipe = Object.Instantiate(
                pipePrefab,
                pos,
                Quaternion.identity,
                _levelView.transform
            );
            _pipes.Add(pipe);
        }
    }

    public void Dispose()
    {
        _timer.DRAW_GIZMOS -= Timer_DRAW_GIZMOS;

        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            Object.Destroy(_pipes[i].gameObject);
            _pipes.RemoveAt(i);
        }
    }

    private void Timer_DRAW_GIZMOS()
    {
        var point = GetMouseWorldPosition();
        Gizmos.DrawWireSphere(point, 0.5f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_left, 1);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_right, 1);
    }

    public void MovePipes()
    {
        RecalculateBounds();

        for (int i = 0; i < _pipes.Count; i++)
        {
            MovePipe(_pipes[i]);
        }
    }

    private void RecalculateBounds()
    {
        _left = GetScreenLeftWorldPoint();
        _right = GetScreenRightWorldPoint();
    }

    private void MovePipe(GameObject pipe)
    {
        pipe.transform.position +=
            _gameConfig.GameSettings.PipeHorizontalSpeed * Time.deltaTime * Vector3.left;
    }

    private Vector3 GetMouseWorldPosition()
    {
        var mousePosition = Input.mousePosition;
        return ScreenToWorldPosition(mousePosition);
    }

    private Vector3 GetScreenLeftWorldPoint()
    {
        return ScreenToWorldPosition(new Vector3(0, Screen.height * 0.5f, 0));
    }

    private Vector3 GetScreenRightWorldPoint()
    {
        return ScreenToWorldPosition(new Vector3(Screen.width, Screen.height * 0.5f, 0));
    }

    private Vector3 ScreenToWorldPosition(Vector3 screenPosition)
    {
        var plane = new Plane(Vector3.forward, Vector3.zero);
        var ray = _camera.ScreenPointToRay(screenPosition);
        if (plane.Raycast(ray, out var distance))
        {
            var point = ray.GetPoint(distance);
            return point;
        }

        return Vector3.zero;
    }

    private Vector3 GetNextSpawnPointForPipe()
    {
        if (_pipes.Count > 0)
        {
            var lastPipePos = _pipes[_pipes.Count - 1].transform.position;
            var gapOffset = Vector3.right * _gameConfig.GameSettings.PipeHorizontalGap;
            var pos = lastPipePos + gapOffset;
            return pos;
        }

        var horizontalOffset = Vector3.right * 2;
        return _right + horizontalOffset;
    }
}
