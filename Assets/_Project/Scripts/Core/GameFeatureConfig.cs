namespace RaftarRush.Core
{
    /// <summary>
    /// Owner-configurable feature flags (Section 11.3).
    /// All monetisation switches default to false in development.
    /// </summary>
    public sealed class GameFeatureFlags
    {
        public bool AdsEnabled { get; set; }
        public bool RewardedAdsEnabled { get; set; }
        public bool CosmeticStoreEnabled { get; set; }
        public bool IapEnabled { get; set; }
        public bool DeveloperUnlocksEnabled { get; set; }

        public static GameFeatureFlags CreateDevelopmentDefaults()
        {
            return new GameFeatureFlags
            {
                AdsEnabled = false,
                RewardedAdsEnabled = false,
                CosmeticStoreEnabled = false,
                IapEnabled = false,
                DeveloperUnlocksEnabled = false
            };
        }
    }

#if UNITY_5_3_OR_NEWER
    [UnityEngine.CreateAssetMenu(menuName = "Raftar Rush/Config/Game Feature Config", fileName = "GameFeatureConfig")]
    public sealed class GameFeatureConfig : UnityEngine.ScriptableObject
    {
        [UnityEngine.Header("Monetisation (Off by default in development)")]
        [UnityEngine.SerializeField] private bool adsEnabled = false;
        [UnityEngine.SerializeField] private bool rewardedAdsEnabled = false;
        [UnityEngine.SerializeField] private bool cosmeticStoreEnabled = false;
        [UnityEngine.SerializeField] private bool iapEnabled = false;

        [UnityEngine.Header("Development")]
        [UnityEngine.SerializeField] private bool developerUnlocksEnabled = false;

        public GameFeatureFlags ToRuntimeFlags()
        {
            bool devAllowed = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            devAllowed = developerUnlocksEnabled;
#endif
            return new GameFeatureFlags
            {
                AdsEnabled = adsEnabled,
                RewardedAdsEnabled = adsEnabled && rewardedAdsEnabled,
                CosmeticStoreEnabled = cosmeticStoreEnabled,
                IapEnabled = cosmeticStoreEnabled && iapEnabled,
                DeveloperUnlocksEnabled = devAllowed
            };
        }
    }
#endif
}
