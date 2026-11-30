using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] Button interstitialButton;
    [SerializeField] Button rewardedButton;
    [SerializeField] Button bannerButton;
    [SerializeField] Button appOpenButton;
    [SerializeField] Button mrecButton;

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

    void SetStatus(AdManager.AdFormat format, string message, bool interactable)
    {
        var (status, button) = format switch
        {
            AdManager.AdFormat.Interstitial => (interstitialStatus, interstitialButton),
            AdManager.AdFormat.Rewarded => (rewardedStatus, rewardedButton),
            AdManager.AdFormat.Banner => (bannerStatus, bannerButton),
            AdManager.AdFormat.AppOpen => (appOpenStatus, appOpenButton),
            AdManager.AdFormat.Mrec => (mrecStatus, mrecButton),
            _ => (maxDebuggerStatus, null)
        };

        if (status)
            status.text = message;
        if (button)
            button.interactable = interactable;
    }
}
