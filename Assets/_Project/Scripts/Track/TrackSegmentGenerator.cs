using System;
using System.Collections.Generic;

namespace RaftarRush.Track
{
    public enum LaneHazardKind
    {
        Clear = 0,
        JumpOver = 1,
        SlideUnder = 2,
        SolidTrainOrBarrier = 3
    }

    public sealed class ObstacleRowPattern
    {
        public string PatternId { get; }
        public LaneHazardKind[] Lanes { get; } // Always length 3 (Left, Center, Right)

        public ObstacleRowPattern(string patternId, LaneHazardKind left, LaneHazardKind center, LaneHazardKind right)
        {
            PatternId = patternId;
            Lanes = new[] { left, center, right };
        }

        /// <summary>
        /// Ensures at least one lane is traversable (Clear, JumpOver, or SlideUnder)
        /// so no impossible full-width wall is ever generated (Section 5.4).
        /// </summary>
        public bool HasFairTraversalPath()
        {
            for (int i = 0; i < 3; i++)
            {
                if (Lanes[i] != LaneHazardKind.SolidTrainOrBarrier)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public sealed class TrackSegmentSpec
    {
        public string SegmentId { get; set; } = string.Empty;
        public string RouteTheme { get; set; } = "lahore_station";
        public float Length { get; set; } = 30f;
        public string EntryConnector { get; set; } = "standard_3lane";
        public string ExitConnector { get; set; } = "standard_3lane";
        public int DifficultyRating { get; set; } = 1;
        public string SetPieceTag { get; set; } = string.Empty;
        public List<ObstacleRowPattern> AllowedPatterns { get; set; } = new List<ObstacleRowPattern>();
    }

    public sealed class GeneratedSegmentInstance
    {
        public TrackSegmentSpec Spec { get; set; }
        public ObstacleRowPattern SelectedPattern { get; set; }
        public int Seed { get; set; }
    }

    /// <summary>
    /// Deterministic, seeded track segment generator with connector compatibility
    /// and fair-path obstacle validation (Section 5.4).
    /// </summary>
    public sealed class TrackSegmentGenerator
    {
        private readonly List<TrackSegmentSpec> _catalog;
        private readonly Random _rng;
        private string _lastExitConnector = "standard_3lane";

        public int RunSeed { get; }

        public TrackSegmentGenerator(IEnumerable<TrackSegmentSpec> catalog, int runSeed)
        {
            if (catalog == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            _catalog = new List<TrackSegmentSpec>(catalog);
            if (_catalog.Count == 0)
            {
                throw new ArgumentException("Track segment catalog cannot be empty.", nameof(catalog));
            }

            RunSeed = runSeed;
            _rng = new Random(runSeed);
        }

        public GeneratedSegmentInstance GenerateNext(string routeTheme, int maxDifficulty)
        {
            var candidates = new List<TrackSegmentSpec>();
            foreach (var spec in _catalog)
            {
                if (!string.Equals(spec.RouteTheme, routeTheme, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.Equals(spec.EntryConnector, _lastExitConnector, StringComparison.Ordinal))
                {
                    continue;
                }

                if (spec.DifficultyRating > maxDifficulty)
                {
                    continue;
                }

                candidates.Add(spec);
            }

            // Fallback to any matching connector if theme/difficulty filter is too narrow
            if (candidates.Count == 0)
            {
                foreach (var spec in _catalog)
                {
                    if (string.Equals(spec.EntryConnector, _lastExitConnector, StringComparison.Ordinal))
                    {
                        candidates.Add(spec);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                candidates.Add(_catalog[0]);
            }

            TrackSegmentSpec chosen = candidates[_rng.Next(candidates.Count)];
            _lastExitConnector = chosen.ExitConnector;

            ObstacleRowPattern chosenPattern = PickFairPattern(chosen.AllowedPatterns);

            return new GeneratedSegmentInstance
            {
                Spec = chosen,
                SelectedPattern = chosenPattern,
                Seed = RunSeed
            };
        }

        private ObstacleRowPattern PickFairPattern(List<ObstacleRowPattern> patterns)
        {
            if (patterns == null || patterns.Count == 0)
            {
                return new ObstacleRowPattern("default_clear", LaneHazardKind.Clear, LaneHazardKind.Clear, LaneHazardKind.Clear);
            }

            var fair = new List<ObstacleRowPattern>();
            foreach (var p in patterns)
            {
                if (p != null && p.HasFairTraversalPath())
                {
                    fair.Add(p);
                }
            }

            if (fair.Count == 0)
            {
                return new ObstacleRowPattern("fallback_clear", LaneHazardKind.Clear, LaneHazardKind.Clear, LaneHazardKind.Clear);
            }

            return fair[_rng.Next(fair.Count)];
        }
    }
}
