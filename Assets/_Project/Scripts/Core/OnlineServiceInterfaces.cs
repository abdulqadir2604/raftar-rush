using System;
using System.Collections.Generic;

namespace RaftarRush.Core
{
    public interface ILeaderboardService
    {
        bool IsAvailable { get; }
        void SubmitScore(string boardId, long score);
    }

    public interface ICloudSaveService
    {
        bool IsAvailable { get; }
        void RequestSync(Action<bool> onComplete = null);
    }

    public interface IPlayerIdentityService
    {
        bool IsSignedIn { get; }
        string PlayerId { get; }
    }

    public interface IAnalyticsService
    {
        void TrackEvent(string eventName, IReadOnlyDictionary<string, object> parameters = null);
    }

    public interface IAdsProvider
    {
        bool IsRewardedAdReady(string placementId);
        void ShowRewardedAd(string placementId, Action<bool> onRewardGranted);
    }

    public interface IStoreProvider
    {
        bool IsAvailable { get; }
        void PurchaseProduct(string productId, Action<bool> onComplete);
        void RestorePurchases(Action<bool> onComplete);
    }

    /// <summary>
    /// Offline-first no-op implementations so v1 never blocks on network calls (Section 9.5).
    /// </summary>
    public sealed class OfflineNoOpOnlineServices :
        ILeaderboardService,
        ICloudSaveService,
        IPlayerIdentityService,
        IAnalyticsService,
        IAdsProvider,
        IStoreProvider
    {
        public bool IsAvailable => false;
        public bool IsSignedIn => false;
        public string PlayerId => "local_offline";

        public void SubmitScore(string boardId, long score) { }
        public void RequestSync(Action<bool> onComplete = null) => onComplete?.Invoke(false);
        public void TrackEvent(string eventName, IReadOnlyDictionary<string, object> parameters = null) { }
        public bool IsRewardedAdReady(string placementId) => false;
        public void ShowRewardedAd(string placementId, Action<bool> onRewardGranted) => onRewardGranted?.Invoke(false);
        public void PurchaseProduct(string productId, Action<bool> onComplete) => onComplete?.Invoke(false);
        public void RestorePurchases(Action<bool> onComplete) => onComplete?.Invoke(false);
    }
}
