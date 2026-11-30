using GoogleMobileAds.Api;
using UnityEngine;

[CreateAssetMenu(menuName = "SDK Demo/AdMob Config")]
public sealed class AdMobConfig : ScriptableObject
{
    [Header("Ad Units")]
    [SerializeField] string interstitialId;
    [SerializeField] string rewardedId;
    [SerializeField] string bannerId;
    [SerializeField] string appOpenId;
    [SerializeField] string mrecId;
    [SerializeField] AdPosition bannerPosition = AdPosition.Bottom;
    [SerializeField] AdPosition mrecPosition = AdPosition.Bottom;

    public string InterstitialId => interstitialId;
    public string RewardedId => rewardedId;
    public string BannerId => bannerId;
    public string AppOpenId => appOpenId;
    public string MrecId => mrecId;
    public AdPosition BannerPosition => bannerPosition;
    public AdPosition MrecPosition => mrecPosition;
}
