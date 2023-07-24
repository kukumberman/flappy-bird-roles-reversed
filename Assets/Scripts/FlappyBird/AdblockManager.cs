using System;
using Injection;
using Project;

public sealed class AdblockManager
{
    public event Action OnChanged;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private IAdvertisementManager _advertisementManager;

    public bool HasAdblocker => _gameModel.HasAdblocker;

    public void PurchasedSuccessfully()
    {
        _gameModel.HasAdblocker = true;
        _gameModel.Save();

        OnChanged.SafeInvoke();

        _advertisementManager.DestroyBannerAd();
    }

    public void Reset()
    {
        _gameModel.HasAdblocker = false;
        _gameModel.Save();

        OnChanged.SafeInvoke();

        _advertisementManager.CreateBannerView();
    }
}
