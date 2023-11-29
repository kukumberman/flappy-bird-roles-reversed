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
    private bool _overrideSeed;

    [SerializeField]
    private int _overridenSeed;

    [Header("Debug")]
    [SerializeField]
    private int _debugPrintCount;

    [Header("Prefabs")]
    [SerializeField]
    private PickableCurrencyItemView _prefabCoinSingle;

    [SerializeField]
    private PickableCurrencyItemView _prefabCoinBag;

    [SerializeField]
    private PickableCurrencyItemView _prefabDiamondSingle;

    [SerializeField]
    private PickableCurrencyItemView _prefabDiamondBag;

    [Header("Properties")]
    [SerializeField]
    private int _minScoreCoinBag;

    [SerializeField]
    private int _stepCoinBag;

    [SerializeField]
    private int _stepDiamondSingle;

    [SerializeField]
    private int _stepDiamondBag;

    [Inject]
    private Context _context;

    private PipeManager _pipeManager;
    private ScoreManager _scoreManager;

    private Dictionary<PipeView, PickableCurrencyItemView> _pipesWithCoin = new();

    private Random _random;

    private int _counterSpawnedSequence;
    private int _counterNotSpawnedSequence;

    private int _totalCount;

    public void Initialize()
    {
        _scoreManager = _context.Get<ScoreManager>();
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
        _totalCount += 1;

        if (_totalCount == _scoreManager.MaxScore && _totalCount > _minScoreCoinBag)
        {
            SpawnPrefabAndAttachTo(_prefabCoinBag, pipe);
            return;
        }

        if (_totalCount % _stepDiamondBag == 0)
        {
            SpawnPrefabAndAttachTo(_prefabDiamondBag, pipe);
            return;
        }

        if (_totalCount % _stepDiamondSingle == 0)
        {
            SpawnPrefabAndAttachTo(_prefabDiamondSingle, pipe);
            return;
        }

        if (_totalCount % _stepCoinBag == 0)
        {
            SpawnPrefabAndAttachTo(_prefabCoinBag, pipe);
            return;
        }

        if (ShouldSpawn())
        {
            SpawnPrefabAndAttachTo(_prefabCoinSingle, pipe);
            return;
        }
    }

    private void PipeManager_OnPipeDestroyed(PipeView pipe)
    {
        if (_pipesWithCoin.Remove(pipe, out var coin))
        {
            Destroy(coin.gameObject);
        }
    }

    private void SpawnPrefabAndAttachTo(PickableCurrencyItemView prefab, PipeView pipe)
    {
        var item = Instantiate(prefab, pipe.transform);
        _pipesWithCoin.Add(pipe, item);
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
        _totalCount = 0;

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
