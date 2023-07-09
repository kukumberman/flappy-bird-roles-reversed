using System.Collections.Generic;
using Game.Core;
using Game.UI;
using Injection;
using Project.Config;
using UnityEngine;

public sealed class PipeManager
{
    private const float kPipeHorizontalOffset = 2;

    [Inject]
    private GameView _gameView;

    [Inject]
    private LevelView _levelView;

    [Inject]
    private Timer _timer;

    [Inject]
    private FlappyBirdController _birdController;

    [Inject]
    private ProjectGameConfig _gameConfig;

    private Camera _camera;

    private Vector3 _topLeft;
    private Vector3 _bottomRight;

    private List<PipeView> _pipes = new();

    private float _nextTimeWhenClickAllowed;

    private float _pipeVerticalHeight;

    public void Initialize()
    {
        _camera = _gameView.Camera;
        _timer.DRAW_GIZMOS += Timer_DRAW_GIZMOS;

        RecalculateBounds();

        //var pipe1 = SpawnPipe();
        //pipe1.DisplayAsSolid();

        var pipe2 = SpawnPipe();
        pipe2.DisplayAsGhost();

        UpdateGroundPlaneHeight();
    }

    public void Dispose()
    {
        _timer.DRAW_GIZMOS -= Timer_DRAW_GIZMOS;

        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            DestroyPipe(_pipes[i]);
            _pipes.RemoveAt(i);
        }
    }

    private void Timer_DRAW_GIZMOS()
    {
        var point = GetMouseWorldPosition();
        Gizmos.DrawWireSphere(point, 0.5f);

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

    public void MovePipes()
    {
        RecalculateBounds();

        for (int i = 0; i < _pipes.Count; i++)
        {
            MovePipe(_pipes[i]);
        }

        RemovePipesIfNeeded();

        CalculateTimeToCollision();
    }

    public void HandleClick()
    {
        if (Time.time > _nextTimeWhenClickAllowed)
        {
            _nextTimeWhenClickAllowed = Time.time + _gameConfig.GameSettings.PipeConstructCooldown;
            SpawnNextPipe();
        }
    }

    private void SpawnNextPipe()
    {
        if (_pipes.Count == 0)
        {
            var pipe = SpawnPipe();
            pipe.DisplayAsGhost();
            return;
        }

        var lastPipe = _pipes[_pipes.Count - 1];
        lastPipe.DisplayAsSolid();

        var newPipe = SpawnPipe();
        newPipe.DisplayAsGhost();

        _levelView.AudioPipeConstruction.PlayRandomSound();
    }

    public void MoveLastPipeVertically()
    {
        if (_pipes.Count == 0)
        {
            return;
        }

        var lastPipe = _pipes[_pipes.Count - 1];
        var point = GetMouseWorldPosition();

        var halfHeight = lastPipe.GetTotalHeight() * 0.5f;
        var min = _topLeft.y - halfHeight;
        var max = _bottomRight.y + halfHeight;

        point.y = Mathf.Clamp(point.y, min, max);

        var t01 = _gameConfig.GameSettings.PipeVerticalSmoothness01 * 50 * Time.deltaTime;
        _pipeVerticalHeight = Mathf.Lerp(_pipeVerticalHeight, point.y, t01);

        lastPipe.SetHeight(_pipeVerticalHeight);
    }

    private PipeView SpawnPipe()
    {
        var randomIndex = Random.Range(0, _levelView.PipePrefabs.Count);
        var pipePrefab = _levelView.PipePrefabs[randomIndex];
        var pos = GetNextSpawnPointForPipe();
        var pipe = Object.Instantiate(
            pipePrefab,
            pos,
            Quaternion.identity,
            _levelView.PipeParent.transform
        );
        pipe.RandomizeAngle();
        _pipes.Add(pipe);
        return pipe;
    }

    private void UpdateGroundPlaneHeight()
    {
        var ground = _levelView.GroundPlane.transform;
        var pos = ground.position;
        pos.y = _bottomRight.y;
        ground.position = pos;
    }

    private void RecalculateBounds()
    {
        _topLeft = ScreenToWorldPosition(new Vector3(0, Screen.height, 0));
        _bottomRight = ScreenToWorldPosition(new Vector3(Screen.width, 0, 0));
    }

    private void RemovePipesIfNeeded()
    {
        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            var pipe = _pipes[i];

            if (pipe.transform.position.x + kPipeHorizontalOffset < _topLeft.x)
            {
                DestroyPipe(pipe);
                _pipes.RemoveAt(i);
            }
        }
    }

    private void CalculateTimeToCollision()
    {
        var x = _birdController.View.transform.position.x;
        var firstPipeInFrontOfBird = _pipes.Find(pipe => pipe.transform.position.x > x);

        if (firstPipeInFrontOfBird == null)
        {
            return;
        }

        if (firstPipeInFrontOfBird.IsSolid)
        {
            return;
        }

        var distance = firstPipeInFrontOfBird.transform.position.x - x;

        if (distance < _gameConfig.GameSettings.PipeAutoConstructDistance)
        {
            HandleClick();
        }
    }

    private void MovePipe(PipeView pipe)
    {
        pipe.transform.position +=
            _gameConfig.GameSettings.PipeHorizontalSpeed * Time.deltaTime * Vector3.left;
    }

    private void DestroyPipe(PipeView pipe)
    {
        Object.Destroy(pipe.gameObject);
    }

    private Vector3 GetMouseWorldPosition()
    {
        var mousePosition = Input.mousePosition;
        return ScreenToWorldPosition(mousePosition);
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

        var horizontalOffset = Vector3.right * kPipeHorizontalOffset;
        var right = _bottomRight;
        right.y = 0;
        return right + horizontalOffset;
    }
}
