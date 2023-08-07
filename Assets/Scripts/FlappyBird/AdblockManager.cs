using System;
using Game.Enums;
using Game.Managers;
using Injection;
using Project;

public sealed class AdblockManager
{
    public const string ADBLOCK_PRODUCT_ID = "adblock";

    public event Action OnChanged;

    [Inject]
    private ProjectGameModel _gameModel;

    [Inject]
    private IAdvertisementManager _advertisementManager;

    [Inject]
    private HudManager _hudManager;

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

    public bool ShouldShowBanner()
    {
        if (_hudManager.Orientation != HudOrientation.Vertical)
        {
            return false;
        }

        if (!_gameModel.TutorialCompleted)
        {
            return false;
        }

        if (_gameModel.HasAdblocker)
        {
            return false;
        }

        return true;
    }
}
