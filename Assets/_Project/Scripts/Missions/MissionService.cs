using System;
using System.Collections.Generic;
using RaftarRush.Save;

namespace RaftarRush.Missions
{
    public enum MissionObjectiveType
    {
        CollectCoins = 0,
        ReachDistance = 1,
        JumpCount = 2,
        UsePowerUp = 3,
        CleanRunDistance = 4
    }

    public sealed class MissionSpec
    {
        public string MissionId { get; set; } = string.Empty;
        public string TitleKey { get; set; } = string.Empty;
        public MissionObjectiveType ObjectiveType { get; set; }
        public int TargetCount { get; set; }
        public int CoinReward { get; set; }
    }

    public sealed class MissionService
    {
        private readonly ISaveService _saveService;
        private readonly List<MissionSpec> _missions;

        public IReadOnlyList<MissionSpec> ActiveMissions => _missions;

        public MissionService(ISaveService saveService, IEnumerable<MissionSpec> missions)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            _missions = new List<MissionSpec>(missions ?? Array.Empty<MissionSpec>());
        }

        public int GetProgress(string missionId)
        {
            return _saveService.Current.MissionProgress.TryGetValue(missionId, out int val) ? val : 0;
        }

        public bool IsCompleted(MissionSpec mission)
        {
            return GetProgress(mission.MissionId) >= mission.TargetCount;
        }

        public int ReportProgress(MissionObjectiveType type, int delta)
        {
            if (delta <= 0)
            {
                return 0;
            }

            int totalCoinsAwarded = 0;
            foreach (var mission in _missions)
            {
                if (mission.ObjectiveType != type)
                {
                    continue;
                }

                int before = GetProgress(mission.MissionId);
                if (before >= mission.TargetCount)
                {
                    continue;
                }

                int after = Math.Min(mission.TargetCount, before + delta);
                _saveService.Current.MissionProgress[mission.MissionId] = after;

                if (after >= mission.TargetCount)
                {
                    _saveService.Current.SoftCurrency += mission.CoinReward;
                    totalCoinsAwarded += mission.CoinReward;
                }
            }

            if (totalCoinsAwarded > 0)
            {
                _saveService.Save(_saveService.Current);
            }

            return totalCoinsAwarded;
        }
    }
}
