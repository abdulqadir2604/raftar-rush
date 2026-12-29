using System;
using RaftarRush.Core;
using RaftarRush.Economy;

namespace RaftarRush.Monetization
{
    /// <summary>
    /// Owner-configurable monetisation gate (Section 11.3 - 11.5).
    /// Disabling flags removes all ad/store entry points while keeping offline play intact.
    /// </summary>
    public sealed class MonetizationService
    {
        private readonly GameFeatureFlags _flags;
        private readonly IAdsProvider _adsProvider;
        private readonly IStoreProvider _storeProvider;
        private readonly EconomyService _economyService;

        public bool AreRewardedAdsAvailable(string placementId) =>
            _flags.AdsEnabled && _flags.RewardedAdsEnabled && _adsProvider.IsRewardedAdReady(placementId);

        public bool IsCosmeticStoreAvailable =>
            _flags.CosmeticStoreEnabled && _flags.IapEnabled && _storeProvider.IsAvailable;

        public MonetizationService(
            GameFeatureFlags flags,
            IAdsProvider adsProvider,
            IStoreProvider storeProvider,
            EconomyService economyService)
        {
            _flags = flags ?? throw new ArgumentNullException(nameof(flags));
            _adsProvider = adsProvider ?? throw new ArgumentNullException(nameof(adsProvider));
            _storeProvider = storeProvider ?? throw new ArgumentNullException(nameof(storeProvider));
            _economyService = economyService ?? throw new ArgumentNullException(nameof(economyService));
        }

        public void TryWatchRewardedAdForCoins(string placementId, int coinReward, Action<bool> onComplete = null)
        {
            if (!AreRewardedAdsAvailable(placementId) || coinReward <= 0)
            {
                onComplete?.Invoke(false);
                return;
            }

            _adsProvider.ShowRewardedAd(placementId, verified =>
            {
                if (verified)
                {
                    _economyService.GrantCoins(coinReward);
                }

                onComplete?.Invoke(verified);
            });
        }

        public void TryPurchaseCosmeticBundle(string productId, Action<bool> onComplete = null)
        {
            if (!IsCosmeticStoreAvailable || string.IsNullOrWhiteSpace(productId))
            {
                onComplete?.Invoke(false);
                return;
            }

            _storeProvider.PurchaseProduct(productId, onComplete);
        }
    }
}
