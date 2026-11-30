using UnityEngine;

[CreateAssetMenu(menuName = "SDK Demo/AppLovin Load Settings")]
public sealed class AppLovinLoadSettings : ScriptableObject
{
    [SerializeField] bool loadInterstitial = true;
    [SerializeField] bool loadRewarded;
    [SerializeField] bool loadBanner;
    [SerializeField] bool loadMrec;
    [SerializeField] bool loadAppOpen;
    [SerializeField] bool hideBannerOnCreate = true;
    [SerializeField] bool hideMrecOnCreate = true;

    public bool LoadInterstitial => loadInterstitial;
    public bool LoadRewarded => loadRewarded;
    public bool LoadBanner => loadBanner;
    public bool LoadMrec => loadMrec;
    public bool LoadAppOpen => loadAppOpen;
    public bool HideBannerOnCreate => hideBannerOnCreate;
    public bool HideMrecOnCreate => hideMrecOnCreate;
}
