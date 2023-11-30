using System;

public interface IAdvertisementManager
{
    event Action OnInitialized;
    event Action<string> OnRewardedShown;

    void Initialize();

    void LoadRewardedAd();

    void DestroyRewardedAd();

    bool CanShowRewardedAdv();

    void ShowRewardedAd(string customId = null, Action onComplete = null);

    void CreateBannerView();

    void ShowBannerAd();

    void DestroyBannerAd();
}
