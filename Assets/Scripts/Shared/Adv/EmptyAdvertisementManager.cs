using System;

public sealed class EmptyAdvertisementManager : IAdvertisementManager
{
    public event Action OnInitialized;
    public event Action<string> OnRewardedShown;

    public void Initialize()
    {
        OnInitialized.SafeInvoke();
    }

    public void LoadRewardedAd() { }

    public bool CanShowRewardedAdv()
    {
        return true;
    }

    public void ShowRewardedAd(string customId = null, Action onComplete = null)
    {
        OnRewardedShown.SafeInvoke(customId);
        onComplete.SafeInvoke();
    }

    public void DestroyRewardedAd() { }

    public void CreateBannerView() { }

    public void ShowBannerAd() { }

    public void DestroyBannerAd() { }
}
