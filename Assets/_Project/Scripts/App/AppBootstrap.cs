using System;
using RaftarRush.Audio;
using RaftarRush.Characters;
using RaftarRush.Collectibles;
using RaftarRush.Companions;
using RaftarRush.Core;
using RaftarRush.Economy;
using RaftarRush.Localization;
using RaftarRush.Missions;
using RaftarRush.Monetization;
using RaftarRush.PowerUps;
using RaftarRush.Save;
using RaftarRush.Track;

namespace RaftarRush.App
{
    /// <summary>
    /// Composes and registers all offline-first game services into ServiceRegistry (Section 9.2).
    /// </summary>
    public sealed class AppBootstrap
    {
        public ServiceRegistry Services { get; } = new ServiceRegistry();

        public void Initialize(string saveDirectory, GameFeatureFlags featureFlags = null)
        {
            Services.Clear();

            var flags = featureFlags ?? GameFeatureFlags.CreateDevelopmentDefaults();
            Services.Register(flags);

            var saveService = new SaveService(saveDirectory);
            saveService.Load();
            Services.Register<ISaveService>(saveService);

            var offlineOnlineStubs = new OfflineNoOpOnlineServices();
            Services.Register<ILeaderboardService>(offlineOnlineStubs);
            Services.Register<ICloudSaveService>(offlineOnlineStubs);
            Services.Register<IPlayerIdentityService>(offlineOnlineStubs);
            Services.Register<IAnalyticsService>(offlineOnlineStubs);
            Services.Register<IAdsProvider>(offlineOnlineStubs);
            Services.Register<IStoreProvider>(offlineOnlineStubs);

            var audio = new AudioService();
            var localization = new LocalizationService();
            var settings = new SettingsService(saveService, audio, localization);
            var economy = new EconomyService(saveService);
            var missions = new MissionService(saveService, Array.Empty<MissionSpec>());
            var characters = new CharacterService(saveService);
            var companions = new CompanionService(saveService);
            var postcards = new PostcardAlbumService(saveService, Array.Empty<PostcardSpec>());
            var powerUps = new PowerUpSystem(saveService.Current.PowerUpLevels);
            var score = new ScoreService();
            var routes = new RouteProgressionService(RouteProgressionService.CreateDefaultRoutes());
            var monetization = new MonetizationService(flags, offlineOnlineStubs, offlineOnlineStubs, economy);

            Services.Register(audio);
            Services.Register(localization);
            Services.Register(settings);
            Services.Register(economy);
            Services.Register(missions);
            Services.Register(characters);
            Services.Register(companions);
            Services.Register(postcards);
            Services.Register(powerUps);
            Services.Register(score);
            Services.Register(routes);
            Services.Register(monetization);
        }
    }
}
