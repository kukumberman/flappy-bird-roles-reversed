using System.Collections.Generic;
using Injection;
using UnityEngine;

public sealed class CoinManager : MonoBehaviour
{
    [SerializeField]
    private CoinView _prefab;

    [Inject]
    private Context _context;

    private PipeManager _pipeManager;

    private Dictionary<PipeView, CoinView> _pipesWithCoin = new();

    public void Initialize()
    {
        _pipeManager = _context.Get<PipeManager>();
        _pipeManager.OnPipeSpawned += PipeManager_OnPipeSpawned;
        _pipeManager.OnPipeDestroyed += PipeManager_OnPipeDestroyed;
    }

    public void Dispose()
    {
        _pipeManager.OnPipeSpawned -= PipeManager_OnPipeSpawned;
        _pipeManager.OnPipeDestroyed -= PipeManager_OnPipeDestroyed;
        _pipesWithCoin.Clear();
    }

    public void RemoveCoin(CoinView coin)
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
        var coin = Instantiate(_prefab, pipe.transform);
        _pipesWithCoin.Add(pipe, coin);
    }

    private void PipeManager_OnPipeDestroyed(PipeView pipe)
    {
        if (_pipesWithCoin.Remove(pipe, out var coin))
        {
            Destroy(coin.gameObject);
        }
    }
}
