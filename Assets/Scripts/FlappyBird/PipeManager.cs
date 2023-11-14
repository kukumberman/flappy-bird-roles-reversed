using System.Collections.Generic;
using Game.Managers;
using Game.UI;
using Injection;
using Project.Config;
using UnityEngine;

public sealed class PipeManager
{
    public event System.Action<PipeView> OnFirstPipeSpawned;
    public event System.Action<PipeView> OnPipeSpawned;
    public event System.Action<PipeView> OnPipeDestroyed;

    private const float kPipeHorizontalOffset = 2;

    [Inject]
    private GameView _gameView;

    [Inject]
    private LevelView _levelView;

    [Inject]
    private FlappyBirdController _birdController;

    [Inject]
    private ProjectGameConfig _gameConfig;

    [Inject]
    private HudManager _hudManager;

    private List<PipeView> _pipes = new();

    private float _pipeTargetVerticalHeight;
    private float _pipeVerticalHeight;

    private BoundsManager _boundsManager;

    private int _count;

    public List<PipeView> Pipes => _pipes;

    public void Initialize()
    {
        _count = 0;
        _boundsManager = new BoundsManager(_gameView.Camera, 0);
        _boundsManager.CalculateBounds();
    }

    public void Dispose()
    {
        ClearPipes();
    }

    public void SpawnFirstPipe()
    {
        var pipe = SpawnPipe();
        OnFirstPipeSpawned.SafeInvoke(pipe);
    }

    public void MovePipes(bool autospawn = true)
    {
        _boundsManager.CalculateBounds();

        for (int i = 0; i < _pipes.Count; i++)
        {
            MovePipe(_pipes[i]);
        }

        RemovePipesIfNeeded();

        CalculateTimeToCollision(autospawn);
    }

    public void ClearPipes()
    {
        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            OnPipeDestroyed(_pipes[i]);
            DestroyPipe(_pipes[i]);
            _pipes.RemoveAt(i);
        }
    }

    private void MakeLastPipeSolid()
    {
        var lastPipe = _pipes[_pipes.Count - 1];
        lastPipe.DisplayAsSolid();

        _levelView.AudioPipeConstruction.PlayRandomSound();
    }

    public void SetTargetHeight(float y)
    {
        _pipeTargetVerticalHeight = y;
    }

    public void SetTargetHeightImmediately(float y)
    {
        _pipeTargetVerticalHeight = y;
        _pipeVerticalHeight = y;

        if (_pipes.Count > 0)
        {
            var lastPipe = _pipes[_pipes.Count - 1];
            lastPipe.SetHeight(_pipeTargetVerticalHeight);
        }
    }

    public void SetTargetHeightUsingMousePosition(Vector3 mousePosition)
    {
        _pipeTargetVerticalHeight = _boundsManager.ScreenToWorldPosition(mousePosition).y;
    }

    public void MoveLastPipeVertically()
    {
        if (_pipes.Count == 0)
        {
            return;
        }

        // Dima: dumb way
        var offset = 4;
        if (_hudManager.Orientation == Game.Enums.HudOrientation.Vertical)
        {
            offset = 0;
        }

        var lastPipe = _pipes[_pipes.Count - 1];

        var halfHeight = lastPipe.GetTotalHeight() * 0.5f;
        var min = _boundsManager.Top - halfHeight;
        var max = _boundsManager.Bottom + halfHeight;

        min += offset;
        max -= offset;

        var clampedHeight = Mathf.Clamp(_pipeTargetVerticalHeight, min, max);

        var t01 = _gameConfig.GameSettings.Pipe.VerticalSmoothness01 * 50 * Time.deltaTime;
        _pipeVerticalHeight = Mathf.Lerp(_pipeVerticalHeight, clampedHeight, t01);

        lastPipe.SetHeight(_pipeVerticalHeight);
    }

    public PipeView SpawnPipe()
    {
        var position = GetNextSpawnPointForPipe();
        var pipe = SpawnPipeAt(position);
        return pipe;
    }

    public PipeView SpawnPipeOutsideScreenWithDefaultGap()
    {
        var position = GetPositionOutsideScreen();
        var gap = _gameConfig.GameSettings.Pipe.VerticalGap;
        var pipe = SpawnPipeAt(position, gap);
        return pipe;
    }

    private PipeView SpawnPipeAt(Vector3 position)
    {
        var pipeConfig = _gameConfig.GameSettings.Pipe;
        var gap = pipeConfig.VerticalGap;
        if (_count < pipeConfig.EasySpawnCount)
        {
            var t01 = (float)_count / pipeConfig.EasySpawnCount;
            gap = Mathf.Lerp(pipeConfig.EasyVerticalGap, pipeConfig.VerticalGap, t01);
            _count++;
        }

        return SpawnPipeAt(position, gap);
    }

    private PipeView SpawnPipeAt(Vector3 position, float gap)
    {
        var randomIndex = Random.Range(0, _levelView.PipePrefabs.Count);
        var pipePrefab = _levelView.PipePrefabs[randomIndex];
        var pipe = Object.Instantiate(
            pipePrefab,
            position,
            Quaternion.identity,
            _levelView.PipeParent.transform
        );
        pipe.RandomizeAngle();

        pipe.SetVerticalGap(gap);
        pipe.DisplayAsGhost();
        _pipes.Add(pipe);
        OnPipeSpawned.SafeInvoke(pipe);
        return pipe;
    }

    private void RemovePipesIfNeeded()
    {
        for (int i = _pipes.Count - 1; i >= 0; i--)
        {
            var pipe = _pipes[i];

            if (pipe.transform.position.x + kPipeHorizontalOffset < _boundsManager.Left)
            {
                OnPipeDestroyed.SafeInvoke(pipe);
                DestroyPipe(pipe);
                _pipes.RemoveAt(i);
            }
        }
    }

    private void CalculateTimeToCollision(bool autospawn)
    {
        var x = _birdController.View.transform.position.x;
        var firstPipeInFrontOfBird = _pipes.Find(pipe => pipe.transform.position.x > x);

        if (firstPipeInFrontOfBird == null)
        {
            if (autospawn)
            {
                MakeLastPipeSolid();

                SpawnPipe();
            }

            return;
        }

        if (firstPipeInFrontOfBird.IsSolid)
        {
            return;
        }

        var distance = firstPipeInFrontOfBird.transform.position.x - x;

        if (distance < _gameConfig.GameSettings.Pipe.AutoConstructDistance)
        {
            MakeLastPipeSolid();

            if (autospawn)
            {
                SpawnPipe();
            }
        }
    }

    private void MovePipe(PipeView pipe)
    {
        pipe.transform.position +=
            _gameConfig.GameSettings.Pipe.HorizontalSpeed * Time.deltaTime * Vector3.left;
    }

    private void DestroyPipe(PipeView pipe)
    {
        Object.Destroy(pipe.gameObject);
    }

    private Vector3 GetNextSpawnPointForPipe()
    {
        if (_pipes.Count > 0)
        {
            var lastPipePos = _pipes[_pipes.Count - 1].transform.position;
            var gapOffset = Vector3.right * _gameConfig.GameSettings.Pipe.HorizontalGap;
            var pos = lastPipePos + gapOffset;
            return pos;
        }

        return GetPositionOutsideScreen();
    }

    private Vector3 GetPositionOutsideScreen()
    {
        return new Vector3(_boundsManager.Right + kPipeHorizontalOffset, 0, _boundsManager.Depth);
    }
}
