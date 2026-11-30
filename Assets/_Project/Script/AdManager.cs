using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

public sealed class AdManager : MonoBehaviour
{
    [SerializeField] AdMobConfig adMobConfig;
    [SerializeField] AppLovinConfig appLovinConfig;
    [SerializeField] AppLovinLoadSettings appLovinLoadSettings;

    public enum AdFormat
    {
        Interstitial,
        Rewarded,
        Banner,
        AppOpen,
        Mrec,
        Max
    }

    public event Action<AdFormat, string, bool> StatusChanged;
#if UNITY_EDITOR
    public event Action<bool> FullscreenVisibilityChanged;
#endif

    public bool IsMaxReady { get; private set; }

    Action showInterstitial;
    Action showRewarded;
    Action showBanner;
    Action showAppOpen;
    Action showMrec;
    Action destroyAds;
    Action hideBanner;
    bool fullscreenBusy;

    void Start()
    {
#if UNITY_ANDROID || UNITY_EDITOR
        InitializeAdMob();
#else
        SetAdMobStatus("AdMob is available on Android.");
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        InitializeMax();
#else
        SetStatus(AdFormat.Max, "Use an Android build for MAX.");
#endif
    }

    void InitializeAdMob()
    {
        MobileAds.Initialize(OnAdMobInitialized);

        void OnAdMobInitialized(InitializationStatus status)
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() => PrepareAds(status));
        }

        void PrepareAds(InitializationStatus status)
        {
            if (!this)
                return;

            if (status == null)
            {
                SetAdMobStatus("Initialization failed");
                return;
            }

            showInterstitial = PrepareAdMob<InterstitialAd>(AdFormat.Interstitial, adMobConfig.InterstitialId, InterstitialAd.Load,
                ad => new FullscreenAd
                {
                    CanShow = ad.CanShowAd,
                    Show = ad.Show,
                    Destroy = ad.Destroy,
                    RegisterClosed = finish => ad.OnAdFullScreenContentClosed += () => finish("Ad closed."),
                    RegisterFailed = finish => ad.OnAdFullScreenContentFailed += error => finish(error.GetMessage())
                });
            showRewarded = PrepareAdMob<RewardedAd>(AdFormat.Rewarded, adMobConfig.RewardedId, RewardedAd.Load, ad =>
            {
                var rewardMessage = "No reward earned.";
                return new FullscreenAd
                {
                    CanShow = ad.CanShowAd,
                    Show = () => ad.Show(reward => rewardMessage = $"Reward earned: {reward.Amount} {reward.Type}"),
                    Destroy = ad.Destroy,
                    RegisterClosed = finish => ad.OnAdFullScreenContentClosed += () => finish(rewardMessage),
                    RegisterFailed = finish => ad.OnAdFullScreenContentFailed += error => finish(error.GetMessage())
                };
            });
            if (!string.IsNullOrWhiteSpace(adMobConfig.AppOpenId))
                showAppOpen = PrepareAdMob<AppOpenAd>(AdFormat.AppOpen, adMobConfig.AppOpenId, AppOpenAd.Load,
                    ad => new FullscreenAd
                    {
                        CanShow = ad.CanShowAd,
                        Show = ad.Show,
                        Destroy = ad.Destroy,
                        RegisterClosed = finish => ad.OnAdFullScreenContentClosed += () => finish("Ad closed."),
                        RegisterFailed = finish => ad.OnAdFullScreenContentFailed += error => finish(error.GetMessage())
                    });
            showBanner = PrepareBanner(AdFormat.Banner, adMobConfig.BannerId,
                AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth), adMobConfig.BannerPosition);
            showMrec = PrepareBanner(AdFormat.Mrec, adMobConfig.MrecId, AdSize.MediumRectangle, adMobConfig.MrecPosition);
        }
    }

    void SetAdMobStatus(string message)
    {
        SetStatus(AdFormat.Interstitial, message);
        SetStatus(AdFormat.Rewarded, message);
        SetStatus(AdFormat.Banner, message);
        SetStatus(AdFormat.AppOpen, message);
        SetStatus(AdFormat.Mrec, message);
    }

    public void ShowInterstitial() => showInterstitial?.Invoke();
    public void ShowRewarded() => showRewarded?.Invoke();
    public void ToggleBanner() => showBanner?.Invoke();
    public void ShowAppOpen() => showAppOpen?.Invoke();
    public void ToggleMrec() => showMrec?.Invoke();

    struct FullscreenAd
    {
        public Func<bool> CanShow;
        public Action Show;
        public Action Destroy;
        public Action<Action<string>> RegisterClosed;
        public Action<Action<string>> RegisterFailed;
    }

    delegate void LoadAd<T>(string id, AdRequest request, Action<T, LoadAdError> onLoaded);

    Action PrepareAdMob<T>(AdFormat format, string id, LoadAd<T> load, Func<T, FullscreenAd> setup)
        where T : class
    {
        FullscreenAd display = default;
        destroyAds += () => display.Destroy?.Invoke();
        var loading = false;
        Load();
        return Show;

        void Load(string previousResult = null, bool showWhenReady = false)
        {
            loading = true;
            if (previousResult == null)
                SetStatus(format, "Loading ad...");

            load(id, new AdRequest(), OnAdLoaded);

            void OnAdLoaded(T ad, LoadAdError error)
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() => HandleLoadResult(ad, error));
            }

            void HandleLoadResult(T ad, LoadAdError error)
            {
                if (!this)
                {
                    if (ad != null)
                        setup(ad).Destroy();
                    return;
                }

                loading = false;
                if (error != null || ad == null)
                {
                    var message = $"Load failed. Tap to retry: {error?.GetMessage()}";
                    SetStatus(format, previousResult == null ? message : $"{previousResult} {message}", true);
                    return;
                }

                display = setup(ad);
                SetStatus(format, previousResult == null ? "Ad ready." : $"{previousResult} Next ad ready.", true);
                if (showWhenReady && display.CanShow())
                    Show();
            }
        }

        void Show()
        {
            if (fullscreenBusy || loading)
                return;

            if (display.CanShow == null || !display.CanShow())
            {
                display.Destroy?.Invoke();
                display = default;
                Load(showWhenReady: true);
                return;
            }

            fullscreenBusy = true;
            display.RegisterClosed(FinishOnMainThread);
            display.RegisterFailed(message => FinishOnMainThread($"Display failed: {message}"));
#if UNITY_EDITOR
            FullscreenVisibilityChanged?.Invoke(true);
#endif
            SetStatus(format, "Showing ad...");
            display.Show();
        }

        void FinishOnMainThread(string message)
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() => FinishShowing(message));
        }

        void FinishShowing(string message)
        {
            if (!this)
                return;

#if UNITY_EDITOR
            FullscreenVisibilityChanged?.Invoke(false);
#endif
            display.Destroy();
            display = default;
            fullscreenBusy = false;
            SetStatus(format, message);
            Load(message);
        }
    }

    Action PrepareBanner(AdFormat format, string id, AdSize size, AdPosition position)
    {
        BannerView view = null;
        var loaded = false;
        Action hide = Hide;

        destroyAds += () => view?.Destroy();
        Load();
        return Toggle;

        void Hide()
        {
            view.Hide();
            hideBanner = null;
            SetStatus(format, "Ad hidden.", true);
        }

        void Toggle()
        {
            if (view == null)
            {
                Load(true);
                return;
            }

            if (!loaded)
                return;

            if (hideBanner == hide)
            {
                hide();
                return;
            }

            hideBanner?.Invoke();
            hideBanner = hide;

            view.Show();
            SetStatus(format, "Ad visible.", true);
        }

        void Load(bool showWhenReady = false)
        {
            var created = new BannerView(id, size, position);
            view = created;
            created.Hide();
            created.OnBannerAdLoaded += () => MobileAdsEventExecutor.ExecuteInUpdate(OnLoaded);
            created.OnBannerAdLoadFailed += error => MobileAdsEventExecutor.ExecuteInUpdate(() => OnLoadFailed(error));

            SetStatus(format, "Loading ad...");
            created.LoadAd(new AdRequest());

            void OnLoaded()
            {
                if (!this || view != created)
                    return;

                loaded = true;
                if (showWhenReady)
                    Toggle();
                else
                {
                    created.Hide();
                    SetStatus(format, "Ad ready.", true);
                }
            }

            void OnLoadFailed(LoadAdError error)
            {
                if (!this || view != created)
                    return;

                view.Destroy();
                view = null;
                loaded = false;
                SetStatus(format, $"Load failed. Tap to retry: {error.GetMessage()}", true);
            }
        }
    }

    void OnDestroy()
    {
        MaxSdkCallbacks.OnSdkInitializedEvent -= OnMaxInitialized;
        destroyAds?.Invoke();
    }

    void InitializeMax()
    {
        SetStatus(AdFormat.Max, "Waiting for MAX SDK.");

        MaxSdkCallbacks.OnSdkInitializedEvent += OnMaxInitialized;
        MaxSdk.InitializeSdk();
    }

    void OnMaxInitialized(MaxSdkBase.SdkConfiguration configuration)
    {
        MaxSdkCallbacks.OnSdkInitializedEvent -= OnMaxInitialized;
        IsMaxReady = true;
        SetStatus(AdFormat.Max, "MAX SDK ready.");

        if (!appLovinConfig || !appLovinLoadSettings)
            return;

        if (appLovinLoadSettings.LoadInterstitial && HasAdUnitId(appLovinConfig.InterstitialId, "Interstitial"))
            MaxSdk.LoadInterstitial(appLovinConfig.InterstitialId);
        if (appLovinLoadSettings.LoadRewarded && HasAdUnitId(appLovinConfig.RewardedId, "Rewarded"))
            MaxSdk.LoadRewardedAd(appLovinConfig.RewardedId);
        if (appLovinLoadSettings.LoadAppOpen && HasAdUnitId(appLovinConfig.AppOpenId, "App Open"))
            MaxSdk.LoadAppOpenAd(appLovinConfig.AppOpenId);

        var bannerId = appLovinConfig.BannerId;
        if (appLovinLoadSettings.LoadBanner && HasAdUnitId(bannerId, "Banner"))
        {
            MaxSdk.CreateBanner(bannerId, new MaxSdkBase.AdViewConfiguration(appLovinConfig.BannerPosition));
            if (appLovinLoadSettings.HideBannerOnCreate)
                MaxSdk.HideBanner(bannerId);
            else
                MaxSdk.ShowBanner(bannerId);
            destroyAds += () => MaxSdk.DestroyBanner(bannerId);
        }

        var mrecId = appLovinConfig.MrecId;
        if (appLovinLoadSettings.LoadMrec && HasAdUnitId(mrecId, "MREC"))
        {
            MaxSdk.CreateMRec(mrecId, new MaxSdkBase.AdViewConfiguration(appLovinConfig.MrecPosition));
            if (appLovinLoadSettings.HideMrecOnCreate)
                MaxSdk.HideMRec(mrecId);
            else
                MaxSdk.ShowMRec(mrecId);
            destroyAds += () => MaxSdk.DestroyMRec(mrecId);
        }
    }

    static bool HasAdUnitId(string id, string format)
    {
        if (!string.IsNullOrWhiteSpace(id))
            return true;

        Debug.LogWarning($"[Ads] MAX {format} preload skipped. Set its ad unit ID in AppLovin Config.");
        return false;
    }

    void SetStatus(AdFormat format, string message, bool interactable = false)
    {
        StatusChanged?.Invoke(format, message, interactable);
        Debug.Log($"[Ads] {format}: {message}");
    }
}
