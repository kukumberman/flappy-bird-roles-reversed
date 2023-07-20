using System.Collections.Generic;
using Game.Core;
using Game.UI;
using Injection;
using Project.Config;
using UnityEngine;

public sealed class PipeManager
{
    public event System.Action<PipeView> OnFirstPipeSpawned;
    public event System.Action<PipeView> OnPipeSpawned;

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

    [Inject]
    private InputManager _inputManager;

    private List<PipeView> _pipes = new();

    private float _pipeVerticalHeight;

    private BoundsManager _boundsManager;

    public void Initialize()
    {
        _timer.DRAW_GIZMOS += Timer_DRAW_GIZMOS;

        _boundsManager = new BoundsManager(_gameView.Camera, 0);
        _boundsManager.CalculateBounds();

        //var pipe1 = SpawnPipe();
        //pipe1.DisplayAsSolid();

        var pipe2 = SpawnPipe();
        pipe2.DisplayAsGhost();
        OnFirstPipeSpawned.SafeInvoke(pipe2);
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

        _boundsManager.DrawGizmo();
    }

    public void MovePipes()
    {
        _boundsManager.CalculateBounds();

        for (int i = 0; i < _pipes.Count; i++)
        {
            MovePipe(_pipes[i]);
        }

        RemovePipesIfNeeded();

        CalculateTimeToCollision();
    }

    public void ClearPipes()
    {
        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            DestroyPipe(_pipes[i]);
            _pipes.RemoveAt(i);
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
        var min = _boundsManager.TopLeft.y - halfHeight;
        var max = _boundsManager.BottomRight.y + halfHeight;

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
        pipe.SetVerticalGap(_gameConfig.GameSettings.PipeVerticalGap);
        _pipes.Add(pipe);
        OnPipeSpawned.SafeInvoke(pipe);
        return pipe;
    }

    private void RemovePipesIfNeeded()
    {
        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            var pipe = _pipes[i];

            if (pipe.transform.position.x + kPipeHorizontalOffset < _boundsManager.TopLeft.x)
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
            SpawnNextPipe();
            return;
        }

        if (firstPipeInFrontOfBird.IsSolid)
        {
            return;
        }

        var distance = firstPipeInFrontOfBird.transform.position.x - x;

        if (distance < _gameConfig.GameSettings.PipeAutoConstructDistance)
        {
            SpawnNextPipe();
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
        var mousePosition = _inputManager.GetMousePosition();
        return _boundsManager.ScreenToWorldPosition(mousePosition);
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
        var right = _boundsManager.BottomRight;
        right.y = 0;
        return right + horizontalOffset;
    }
}
