using TMPro;
using UnityEngine;

public sealed class AdsTest : MonoBehaviour
{
    [SerializeField] AdManager adManager;
    [SerializeField] Canvas demoCanvas;
    [SerializeField] TextMeshProUGUI interstitialStatus;
    [SerializeField] TextMeshProUGUI rewardedStatus;
    [SerializeField] TextMeshProUGUI bannerStatus;
    [SerializeField] TextMeshProUGUI appOpenStatus;
    [SerializeField] TextMeshProUGUI mrecStatus;
    [SerializeField] TextMeshProUGUI maxDebuggerStatus;

    void Awake()
    {
        adManager.StatusChanged += SetStatus;
#if UNITY_EDITOR
        adManager.FullscreenVisibilityChanged += SetFullscreenVisibility;
#endif
    }

    void OnDestroy()
    {
        adManager.StatusChanged -= SetStatus;
#if UNITY_EDITOR
        adManager.FullscreenVisibilityChanged -= SetFullscreenVisibility;
#endif
    }

    public void ShowInterstitial() => adManager.ShowInterstitial();
    public void ShowRewarded() => adManager.ShowRewarded();
    public void ToggleBanner() => adManager.ToggleBanner();
    public void ShowAppOpen() => adManager.ShowAppOpen();
    public void ToggleMrec() => adManager.ToggleMrec();

    public void ShowMaxDebugger()
    {
        if (adManager.IsMaxReady)
            MaxSdk.ShowMediationDebugger();
    }

#if UNITY_EDITOR
    void SetFullscreenVisibility(bool visible) => demoCanvas.enabled = !visible;
#endif

    void SetStatus(AdManager.AdFormat format, string message)
    {
        var status = format switch
        {
            AdManager.AdFormat.Interstitial => interstitialStatus,
            AdManager.AdFormat.Rewarded => rewardedStatus,
            AdManager.AdFormat.Banner => bannerStatus,
            AdManager.AdFormat.AppOpen => appOpenStatus,
            AdManager.AdFormat.Mrec => mrecStatus,
            AdManager.AdFormat.Max => maxDebuggerStatus,
            _ => null
        };

        if (status)
            status.text = message;
    }
}
