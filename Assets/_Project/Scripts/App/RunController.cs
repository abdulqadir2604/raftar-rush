using System;
using RaftarRush.Core;
using RaftarRush.Gameplay;
using RaftarRush.Missions;
using RaftarRush.PowerUps;
using RaftarRush.Save;
using RaftarRush.Track;

namespace RaftarRush.App
{
    /// <summary>
    /// Coordinates a single run lifecycle: movement, score, power-ups, missions,
    /// seeded track generation, and saving results offline.
    /// </summary>
    public sealed class RunController
    {
        private readonly PlayerMovementModel _movement;
        private readonly PowerUpSystem _powerUps;
        private readonly ScoreService _score;
        private readonly MissionService _missions;
        private readonly ISaveService _saveService;

        public TrackSegmentGenerator SegmentGenerator { get; }
        public int RunSeed { get; }
        public bool IsRunActive => _movement.State != PlayerMovementState.Ready && _movement.State != PlayerMovementState.Dead;

        public RunController(
            PlayerMovementModel movement,
            PowerUpSystem powerUps,
            ScoreService score,
            MissionService missions,
            ISaveService saveService,
            TrackSegmentGenerator segmentGenerator)
        {
            _movement = movement ?? throw new ArgumentNullException(nameof(movement));
            _powerUps = powerUps ?? throw new ArgumentNullException(nameof(powerUps));
            _score = score ?? throw new ArgumentNullException(nameof(score));
            _missions = missions;
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            SegmentGenerator = segmentGenerator;
            RunSeed = segmentGenerator?.RunSeed ?? 0;
        }

        public void StartRun()
        {
            _movement.Reset();
            _score.Reset();
            _movement.StartRun();
        }

        public void Tick(float deltaTime)
        {
            if (_movement.State == PlayerMovementState.Paused || _movement.State == PlayerMovementState.Dead || _movement.State == PlayerMovementState.Ready)
            {
                return;
            }

            _movement.Tick(deltaTime);
            _powerUps.Tick(deltaTime);

            float speedMultiplier = _powerUps.IsActive(PowerUpType.ChaiRush) ? 1.35f : 1.0f;
            float distanceDelta = _movement.CurrentSpeed * speedMultiplier * deltaTime;
            _score.AdvanceDistance(distanceDelta, _powerUps.IsActive(PowerUpType.ScoreMultiplier));
        }

        public void HandleObstacleHit(bool isLethalCenterHit)
        {
            if (_powerUps.IsActive(PowerUpType.ChaiRush))
            {
                // Chai Rush bashes through obstacles safely
                _score.AddNearMissBonus(75);
                return;
            }

            if (_powerUps.ConsumeHoverboardShield())
            {
                return;
            }

            if (isLethalCenterHit)
            {
                _movement.OnLethalCollision();
            }
            else
            {
                _movement.OnGlancingCollision();
            }

            if (_movement.State == PlayerMovementState.Dead)
            {
                FinalizeRun();
            }
        }

        public void FinalizeRun()
        {
            long nowUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            _saveService.RecordRunResult(
                _saveService.Current.SelectedCharacterId,
                _score.DistanceMeters,
                _score.Score,
                _score.CoinsCollected,
                nowUtc);

            _missions?.ReportProgress(MissionObjectiveType.CollectCoins, _score.CoinsCollected);
            _missions?.ReportProgress(MissionObjectiveType.ReachDistance, _score.DistanceMeters);
        }
    }
}
