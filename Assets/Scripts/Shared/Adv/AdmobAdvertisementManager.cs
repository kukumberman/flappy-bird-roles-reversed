using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID
using GoogleMobileAds.Api;
#endif

#if UNITY_ANDROID
public sealed class AdmobAdvertisementManager : IAdvertisementManager
{
    // csharpier-ignore
    private const string ANDROID_REWARDED_INTERSTITIAL_ADV_ID = "ca-app-pub-5000239428930283/8289405867";
    private const string ANDROID_REWARDED_ADV_ID = "ca-app-pub-5000239428930283/7228344323";
    private const string ANDROID_BANNER_ADV_ID = "ca-app-pub-5000239428930283/3863297467";

    public event Action OnInitialized;
    public event Action<string> OnRewardedShown;

    private bool _isInitialized;

    private RewardedInterstitialAd _rewardedAd;
    private BannerView _bannerView;

    public void Initialize()
    {
        // Demonstrates how to configure Google Mobile Ads.
        // Google Mobile Ads needs to be run only once and before loading any ads.
        if (_isInitialized)
        {
            return;
        }

        // On Android, Unity is paused when displaying interstitial or rewarded video.
        // This setting makes iOS behave consistently with Android.
        MobileAds.SetiOSAppPauseOnBackground(true);

        // When true all events raised by GoogleMobileAds will be raised
        // on the Unity main thread. The default value is false.
        // https://developers.google.com/admob/unity/quick-start#raise_ad_events_on_the_unity_main_thread
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        // Set your test devices.
        // https://developers.google.com/admob/unity/test-ads
        List<string> deviceIds = new List<string>()
        {
            AdRequest.TestDeviceSimulator,
            // Add your test device IDs (replace with your own device IDs).
#if UNITY_IPHONE
            "96e23e80653bb28980d3f40beb58915c"
#elif UNITY_ANDROID
            "75EF8D155528C04DACBBA6F36F433035"
#endif
        };

        // Configure your RequestConfiguration with Child Directed Treatment
        // and the Test Device Ids.
        RequestConfiguration requestConfiguration = new RequestConfiguration
        {
            TestDeviceIds = deviceIds
        };
        MobileAds.SetRequestConfiguration(requestConfiguration);

        // Initialize the Google Mobile Ads SDK.
        Debug.Log("Google Mobile Ads Initializing.");
        MobileAds.Initialize(
            (InitializationStatus initstatus) =>
            {
                if (initstatus == null)
                {
                    Debug.LogError("Google Mobile Ads initialization failed.");
                    return;
                }

                // If you use mediation, you can check the status of each adapter.
                var adapterStatusMap = initstatus.getAdapterStatusMap();
                if (adapterStatusMap != null)
                {
                    foreach (var item in adapterStatusMap)
                    {
                        Debug.Log(
                            string.Format(
                                "Adapter {0} is {1}",
                                item.Key,
                                item.Value.InitializationState
                            )
                        );
                    }
                }

                Debug.Log("Google Mobile Ads initialization complete.");
                _isInitialized = true;

                OnInitialized.SafeInvoke();
            }
        );
    }

    public void LoadRewardedAd()
    {
        // Dima: do not load in case if available
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            return;
        }

        // Clean up the old ad before loading a new one.
        if (_rewardedAd != null)
        {
            DestroyRewardedAd();
        }

        Debug.Log("Loading rewarded ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        RewardedInterstitialAd.Load(
            ANDROID_REWARDED_INTERSTITIAL_ADV_ID,
            adRequest,
            (RewardedInterstitialAd ad, LoadAdError error) =>
            {
                // If the operation failed with a reason.
                if (error != null)
                {
                    Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (ad == null)
                {
                    Debug.LogError(
                        "Unexpected error: Rewarded load event fired with null ad and null error."
                    );
                    return;
                }

                // The operation completed successfully.
                Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
                _rewardedAd = ad;

                // Register to ad events to extend functionality.
                RegisterEventHandlers(ad);
            }
        );
    }

    public void DestroyRewardedAd()
    {
        if (_rewardedAd != null)
        {
            Debug.Log("Destroying rewarded ad.");
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }
    }

    public bool CanShowRewardedAdv()
    {
        return _rewardedAd != null && _rewardedAd.CanShowAd();
    }

    public void ShowRewardedAd(string customId = null, Action onComplete = null)
    {
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            Debug.Log("Showing rewarded ad.");
            _rewardedAd.Show(
                (Reward reward) =>
                {
                    Debug.Log(
                        string.Format(
                            "Rewarded ad granted a reward: {0} {1}",
                            reward.Amount,
                            reward.Type
                        )
                    );

                    OnRewardedShown.SafeInvoke(customId);

                    onComplete.SafeInvoke();
                }
            );
        }
        else
        {
            Debug.LogError("Rewarded ad is not ready yet.");
        }
    }

    private void RegisterEventHandlers(RewardedInterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(
                string.Format("Rewarded ad paid {0} {1}.", adValue.Value, adValue.CurrencyCode)
            );
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when the ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content with error : " + error);
        };
    }

    public void CreateBannerView()
    {
        Debug.Log("Creating banner view.");

        // If we already have a banner, destroy the old one.
        if (_bannerView != null)
        {
            DestroyBannerAd();
        }

        // Create a 320x50 banner at top of the screen.
        _bannerView = new BannerView(ANDROID_BANNER_ADV_ID, AdSize.Banner, AdPosition.Bottom);

        // Listen to events the banner may raise.
        ListenToBannerAdEvents();

        Debug.Log("Banner view created.");

        _bannerView.LoadAd(new AdRequest());

        ShowBannerAd();
    }

    public void ShowBannerAd()
    {
        if (_bannerView != null)
        {
            Debug.Log("Showing banner view.");
            _bannerView.Show();
        }
    }

    public void DestroyBannerAd()
    {
        if (_bannerView != null)
        {
            Debug.Log("Destroying banner view.");
            _bannerView.Destroy();
            _bannerView = null;
        }
    }

    private void ListenToBannerAdEvents()
    {
        // Raised when an ad is loaded into the banner view.
        _bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : " + _bannerView.GetResponseInfo());
        };
        // Raised when an ad fails to load into the banner view.
        _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : " + error);
        };
        // Raised when the ad is estimated to have earned money.
        _bannerView.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(
                string.Format("Banner view paid {0} {1}.", adValue.Value, adValue.CurrencyCode)
            );
        };
        // Raised when an impression is recorded for an ad.
        _bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        _bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        _bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        _bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }
}
#endif
