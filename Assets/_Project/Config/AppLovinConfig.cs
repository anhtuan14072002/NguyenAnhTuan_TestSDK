using UnityEngine;

[CreateAssetMenu(menuName = "SDK Demo/AppLovin Config")]
public sealed class AppLovinConfig : ScriptableObject
{
    [Header("Ad Units")]
    [SerializeField] string interstitialId;
    [SerializeField] string rewardedId;
    [SerializeField] string bannerId;
    [SerializeField] string appOpenId;
    [SerializeField] string mrecId;
    [SerializeField] MaxSdkBase.AdViewPosition bannerPosition = MaxSdkBase.AdViewPosition.BottomCenter;
    [SerializeField] MaxSdkBase.AdViewPosition mrecPosition = MaxSdkBase.AdViewPosition.BottomCenter;

    public string InterstitialId => interstitialId;
    public string RewardedId => rewardedId;
    public string BannerId => bannerId;
    public string AppOpenId => appOpenId;
    public string MrecId => mrecId;
    public MaxSdkBase.AdViewPosition BannerPosition => bannerPosition;
    public MaxSdkBase.AdViewPosition MrecPosition => mrecPosition;
}
