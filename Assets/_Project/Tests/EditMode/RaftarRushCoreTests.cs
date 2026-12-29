using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using RaftarRush.App;
using RaftarRush.Core;
using RaftarRush.Economy;
using RaftarRush.Gameplay;
using RaftarRush.Input;
using RaftarRush.Localization;
using RaftarRush.PowerUps;
using RaftarRush.Save;
using RaftarRush.Track;

namespace RaftarRush.Tests.EditMode
{
    public sealed class RaftarRushCoreTests
    {
        [Test]
        public void PlayerMovement_RespectsLaneBounds_AndBuffersInput()
        {
            var model = new PlayerMovementModel();
            model.StartRun();

            // Center (1) -> Left (0) -> cannot go further left
            model.QueueInput(SwipeDirection.Left);
            Assert.That(model.CurrentLane, Is.EqualTo(0));
            model.QueueInput(SwipeDirection.Left);
            Assert.That(model.CurrentLane, Is.EqualTo(0));

            // Jump, then buffer a Slide during jump? Wait: Down fast-falls, so test buffering Jump while Stunned
            model.OnGlancingCollision();
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Stunned));
            Assert.That(model.IsPursuerClose, Is.True);

            model.Tick(0.15f); // Still stunned (0.13s remaining)
            model.QueueInput(SwipeDirection.Up); // Buffered within 0.18s window
            model.Tick(0.15f); // Stun ends -> buffered Jump executes
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Jumping));
        }

        [Test]
        public void PlayerMovement_SecondStumbleWithinWindow_IsFatal()
        {
            var model = new PlayerMovementModel();
            model.StartRun();

            model.OnGlancingCollision();
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Stunned));

            model.Tick(0.35f);
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Running));
            Assert.That(model.IsPursuerClose, Is.True);

            model.OnGlancingCollision();
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Dead));
        }

        [Test]
        public void PlayerMovement_PauseAndResume_PreservesState()
        {
            var model = new PlayerMovementModel();
            model.StartRun();
            model.QueueInput(SwipeDirection.Up);
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Jumping));

            model.Pause();
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Paused));
            model.Tick(1.0f);
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Paused));

            model.Resume();
            Assert.That(model.State, Is.EqualTo(PlayerMovementState.Jumping));
        }

        [Test]
        public void TrackGenerator_NeverEmitsImpossibleWall_AndIsSeedDeterministic()
        {
            var impossible = new ObstacleRowPattern("wall", LaneHazardKind.SolidTrainOrBarrier, LaneHazardKind.SolidTrainOrBarrier, LaneHazardKind.SolidTrainOrBarrier);
            var fair = new ObstacleRowPattern("fair_jump", LaneHazardKind.SolidTrainOrBarrier, LaneHazardKind.JumpOver, LaneHazardKind.SolidTrainOrBarrier);

            Assert.That(impossible.HasFairTraversalPath(), Is.False);
            Assert.That(fair.HasFairTraversalPath(), Is.True);

            var catalog = new[]
            {
                new TrackSegmentSpec
                {
                    SegmentId = "lahore_platform_01",
                    RouteTheme = "lahore_station",
                    DifficultyRating = 1,
                    AllowedPatterns = new List<ObstacleRowPattern> { impossible, fair }
                }
            };

            var genA = new TrackSegmentGenerator(catalog, 4242);
            var genB = new TrackSegmentGenerator(catalog, 4242);

            for (int i = 0; i < 10; i++)
            {
                var segA = genA.GenerateNext("lahore_station", 3);
                var segB = genB.GenerateNext("lahore_station", 3);
                Assert.That(segA.SelectedPattern.HasFairTraversalPath(), Is.True);
                Assert.That(segA.SelectedPattern.PatternId, Is.EqualTo(segB.SelectedPattern.PatternId));
            }
        }

        [Test]
        public void SaveService_DetectsTampering_FallsBackToBackup_AndClampsClockRollback()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "RaftarRushTest_" + Guid.NewGuid().ToString("N"));
            try
            {
                var service = new SaveService(tempDir);
                var data = service.Load();
                data.SoftCurrency = 500;
                data.LastDailyMissionDate = "2026-12-29";
                Assert.That(service.Save(data), Is.True);

                // Save a second time so .bak exists with valid 500 coins
                data.SoftCurrency = 750;
                Assert.That(service.Save(data), Is.True);

                // Tamper with primary save file
                string primaryPath = Path.Combine(tempDir, "player_save.json");
                File.WriteAllText(primaryPath, File.ReadAllText(primaryPath).Replace("750", "999999"));

                var reloaded = service.Load();
                Assert.That(reloaded.SoftCurrency, Is.EqualTo(500));

                // Clock rollback should not reset daily missions
                long pastTimestamp = reloaded.LastSavedUtcTimestamp - 86400;
                Assert.That(service.ShouldResetDailyMissions("2026-12-30", pastTimestamp), Is.False);
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }

        [Test]
        public void PowerUpSystem_UpgradesWithCoins_AndConsumesHoverboard()
        {
            var powerUps = new PowerUpSystem();
            int coins = 300;

            Assert.That(powerUps.GetLevel(PowerUpType.ChaiRush), Is.EqualTo(1));
            Assert.That(powerUps.TryUpgradeWithCoins(PowerUpType.ChaiRush, ref coins), Is.True);
            Assert.That(powerUps.GetLevel(PowerUpType.ChaiRush), Is.EqualTo(2));
            Assert.That(coins, Is.EqualTo(50));

            powerUps.Activate(PowerUpType.Hoverboard);
            Assert.That(powerUps.IsActive(PowerUpType.Hoverboard), Is.True);
            Assert.That(powerUps.ConsumeHoverboardShield(), Is.True);
            Assert.That(powerUps.IsActive(PowerUpType.Hoverboard), Is.False);
        }

        [Test]
        public void LocalizationService_SupportsEnglishAndUrduRtl()
        {
            var loc = new LocalizationService();
            loc.LoadTableFromJson("en", "{\"btn_play\":\"Play\"}");
            loc.LoadTableFromJson("ur", "{\"btn_play\":\"کھیلیں\"}");

            loc.SetLanguage("en");
            Assert.That(loc.IsRightToLeft, Is.False);
            Assert.That(loc.Get("btn_play"), Is.EqualTo("Play"));

            loc.SetLanguage("ur");
            Assert.That(loc.IsRightToLeft, Is.True);
            Assert.That(loc.Get("btn_play"), Is.EqualTo("کھیلیں"));
        }

        [Test]
        public void RunController_Economy_Missions_And_Postcards_WorkOffline()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "RaftarRushP2_" + Guid.NewGuid().ToString("N"));
            try
            {
                var save = new SaveService(tempDir);
                save.Load();

                var economy = new EconomyService(save, new[]
                {
                    new RaftarRush.Economy.EconomyItemSpec { ItemId = "outfit_lahore_kurta", SoftCurrencyPrice = 100 }
                });
                var missions = new RaftarRush.Missions.MissionService(save, new[]
                {
                    new RaftarRush.Missions.MissionSpec
                    {
                        MissionId = "m_coins_50",
                        ObjectiveType = RaftarRush.Missions.MissionObjectiveType.CollectCoins,
                        TargetCount = 50,
                        CoinReward = 120
                    }
                });
                var postcards = new RaftarRush.Collectibles.PostcardAlbumService(save, new[]
                {
                    new RaftarRush.Collectibles.PostcardSpec { PostcardId = "pc_lahore_junction", RouteId = "lahore_station" }
                });

                var movement = new PlayerMovementModel();
                var powerUps = new PowerUpSystem();
                var score = new ScoreService();
                var gen = new TrackSegmentGenerator(new[] { new TrackSegmentSpec { SegmentId = "seg_01" } }, 777);
                var run = new RunController(movement, powerUps, score, missions, save, gen);

                run.StartRun();
                run.Tick(2.0f);
                score.AddCoins(60);

                // Chai Rush bashes through obstacles safely
                powerUps.Activate(PowerUpType.ChaiRush);
                run.HandleObstacleHit(isLethalCenterHit: true);
                Assert.That(movement.State, Is.Not.EqualTo(PlayerMovementState.Dead));

                // Expire Chai Rush, then take lethal hit
                powerUps.Tick(10.0f);
                run.HandleObstacleHit(isLethalCenterHit: true);
                Assert.That(movement.State, Is.EqualTo(PlayerMovementState.Dead));

                // Mission rewarded 120 + 60 collected = 180 coins
                Assert.That(economy.Balance, Is.EqualTo(180));
                Assert.That(economy.TryPurchaseWithCoins("outfit_lahore_kurta"), Is.True);
                Assert.That(economy.Balance, Is.EqualTo(80));

                Assert.That(postcards.TryUnlockPostcard("pc_lahore_junction"), Is.True);
                Assert.That(postcards.UnlockedCount, Is.EqualTo(1));
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }

        [Test]
        public void Wardrobe_CompatibilityTags_And_CompanionService_WorkAsExpected()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "RaftarRushP3_" + Guid.NewGuid().ToString("N"));
            try
            {
                var save = new SaveService(tempDir);
                save.Load();
                save.Current.UnlockedItemIds.AddRange(new[] { "head_dupatta", "hat_cap", "ragdoll_alt", "cat_bandana_green" });

                var outfits = new[]
                {
                    new RaftarRush.Characters.OutfitSpec
                    {
                        OutfitId = "head_dupatta",
                        Slot = "headwear",
                        CompatibilityTags = new HashSet<string> { RaftarRush.Characters.OutfitTags.Dupatta }
                    },
                    new RaftarRush.Characters.OutfitSpec
                    {
                        OutfitId = "hat_cap",
                        Slot = "accessory",
                        CompatibilityTags = new HashSet<string> { RaftarRush.Characters.OutfitTags.RequiresHeadwearClearance }
                    }
                };

                var chars = new RaftarRush.Characters.CharacterService(save, outfits);
                Assert.That(chars.EquipOutfit("headwear", "head_dupatta"), Is.True);
                Assert.That(chars.CanEquipOutfit("hat_cap", out string reason), Is.False);
                Assert.That(reason, Is.EqualTo("headwear_clearance_conflict"));

                var companions = new RaftarRush.Companions.CompanionService(save);
                Assert.That(companions.SelectCompanion("ragdoll_alt"), Is.True);
                Assert.That(companions.EquipCosmetic("cat_bandana_green"), Is.True);
                Assert.That(companions.SelectedCompanionId, Is.EqualTo("ragdoll_alt"));
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }

        [Test]
        public void RouteProgression_And_AudioDucking_TransitionCleanly()
        {
            var routes = new RouteProgressionService(RouteProgressionService.CreateDefaultRoutes(), "lahore_station");
            Assert.That(routes.CurrentRoute.RouteId, Is.EqualTo("lahore_station"));
            Assert.That(routes.CurrentTimeOfDay, Is.EqualTo(TimeOfDayPhase.Morning));

            routes.UpdateDistance(1550, allowDynamicTimeOfDay: true);
            Assert.That(routes.CurrentRoute.RouteId, Is.EqualTo("punjab_countryside"));
            Assert.That(routes.CurrentTimeOfDay, Is.EqualTo(TimeOfDayPhase.GoldenHour));

            var audio = new RaftarRush.Audio.AudioService();
            audio.ApplySettings(0.8f, 0.9f);
            audio.CrossfadeMusic(routes.CurrentRoute.MusicKey);
            Assert.That(audio.ActiveMusicKey, Is.EqualTo("bgm_punjab_loop"));

            audio.TriggerStingerWithDucking("stinger_bonus", 1.0f);
            Assert.That(audio.IsDuckingMusic, Is.True);
            Assert.That(audio.EffectiveMusicGain, Is.LessThan(0.5f));

            audio.Tick(1.1f);
            Assert.That(audio.IsDuckingMusic, Is.False);
            Assert.That(audio.EffectiveMusicGain, Is.EqualTo(0.8f).Within(0.001f));
        }

        private sealed class FakeAdsProvider : IAdsProvider
        {
            public bool GrantReward { get; set; }
            public bool IsRewardedAdReady(string placementId) => true;
            public void ShowRewardedAd(string placementId, Action<bool> onRewardGranted) => onRewardGranted?.Invoke(GrantReward);
        }

        [Test]
        public void AppBootstrap_Settings_And_MonetizationFlags_BehaveSafely()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "RaftarRushP5_" + Guid.NewGuid().ToString("N"));
            try
            {
                var boot = new AppBootstrap();
                boot.Initialize(tempDir, GameFeatureFlags.CreateDevelopmentDefaults());

                var settings = boot.Services.Resolve<SettingsService>();
                settings.SetLanguage("ur");
                settings.SetSwipeSensitivity(1.6f);
                Assert.That(boot.Services.Resolve<LocalizationService>().IsRightToLeft, Is.True);
                Assert.That(settings.Current.SwipeSensitivity, Is.EqualTo(1.6f).Within(0.001f));

                // Disabled flags block ads even if provider is ready
                var economy = boot.Services.Resolve<EconomyService>();
                var fakeAds = new FakeAdsProvider { GrantReward = true };
                var disabledMonetization = new RaftarRush.Monetization.MonetizationService(
                    GameFeatureFlags.CreateDevelopmentDefaults(),
                    fakeAds,
                    boot.Services.Resolve<IStoreProvider>(),
                    economy);

                bool result = true;
                disabledMonetization.TryWatchRewardedAdForCoins("bonus_coins", 100, ok => result = ok);
                Assert.That(result, Is.False);
                Assert.That(economy.Balance, Is.EqualTo(0));

                // Enabled flags grant reward only on verified callback
                var enabledFlags = new GameFeatureFlags { AdsEnabled = true, RewardedAdsEnabled = true };
                var enabledMonetization = new RaftarRush.Monetization.MonetizationService(
                    enabledFlags, fakeAds, boot.Services.Resolve<IStoreProvider>(), economy);

                enabledMonetization.TryWatchRewardedAdForCoins("bonus_coins", 100, ok => result = ok);
                Assert.That(result, Is.True);
                Assert.That(economy.Balance, Is.EqualTo(100));
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
        }
    }
}
