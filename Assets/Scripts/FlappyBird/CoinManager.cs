using System;
using System.Collections.Generic;
using Injection;
using UnityEngine;
using Random = System.Random;

public sealed class CoinManager : MonoBehaviour
{
    private const int kAtLeastOneItemInSequence = 5;
    private const int kNoMoreThanInSequence = 3;

    [SerializeField]
    private PickableCurrencyItemView _prefab;

    [SerializeField]
    private bool _overrideSeed;

    [SerializeField]
    private int _overridenSeed;

    [Header("Debug")]
    [SerializeField]
    private int _debugPrintCount;

    [Inject]
    private Context _context;

    private PipeManager _pipeManager;

    private Dictionary<PipeView, PickableCurrencyItemView> _pipesWithCoin = new();

    private Random _random;

    private int _counterSpawnedSequence;
    private int _counterNotSpawnedSequence;

    public void Initialize()
    {
        _pipeManager = _context.Get<PipeManager>();
        _pipeManager.OnPipeSpawned += PipeManager_OnPipeSpawned;
        _pipeManager.OnPipeDestroyed += PipeManager_OnPipeDestroyed;

        Setup();
    }

    public void Dispose()
    {
        _pipeManager.OnPipeSpawned -= PipeManager_OnPipeSpawned;
        _pipeManager.OnPipeDestroyed -= PipeManager_OnPipeDestroyed;
        _pipesWithCoin.Clear();
    }

    public void RemoveCoin(PickableCurrencyItemView coin)
    {
        foreach (var pipe in _pipesWithCoin.Keys)
        {
            if (_pipesWithCoin[pipe] == coin)
            {
                _pipesWithCoin.Remove(pipe);
                Destroy(coin.gameObject);
                break;
            }
        }
    }

    private void PipeManager_OnPipeSpawned(PipeView pipe)
    {
        if (ShouldSpawn())
        {
            var coin = Instantiate(_prefab, pipe.transform);
            _pipesWithCoin.Add(pipe, coin);
        }
    }

    private void PipeManager_OnPipeDestroyed(PipeView pipe)
    {
        if (_pipesWithCoin.Remove(pipe, out var coin))
        {
            Destroy(coin.gameObject);
        }
    }

    private bool ShouldSpawn()
    {
        if (_counterNotSpawnedSequence == kAtLeastOneItemInSequence)
        {
            _counterNotSpawnedSequence = 0;
            _counterSpawnedSequence = 1;

            return true;
        }

        if (_counterSpawnedSequence == kNoMoreThanInSequence)
        {
            _counterSpawnedSequence = 0;
            _counterNotSpawnedSequence = 1;
            return false;
        }

        var random01 = _random.NextDouble();

        var result = random01 > 0.5f;

        if (result)
        {
            _counterSpawnedSequence += 1;
        }
        else
        {
            _counterNotSpawnedSequence += 1;
        }

        return result;
    }

    private void Setup()
    {
        var seed = _overrideSeed ? _overridenSeed : DateTime.Now.Millisecond;
        _random = new Random(seed);

        _counterSpawnedSequence = 0;
        _counterNotSpawnedSequence = 0;
    }

    [ContextMenu(nameof(DebugPrintResult))]
    private void DebugPrintResult()
    {
        Setup();

        var sb1 = new System.Text.StringBuilder();
        var sb2 = new System.Text.StringBuilder();

        for (int i = 0; i < _debugPrintCount; i++)
        {
            var result = ShouldSpawn();
            var symbol = result ? "+" : "-";
            sb1.AppendLine(symbol);
            sb2.Append(symbol);
        }

        Debug.Log(sb1.ToString());
        Debug.Log(sb2.ToString());

        Setup();
    }
}
