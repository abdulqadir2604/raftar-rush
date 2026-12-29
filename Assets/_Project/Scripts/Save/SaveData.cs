using System;
using System.Collections.Generic;

namespace RaftarRush.Save
{
    public sealed class LocalRunEntry
    {
        public string CharacterId { get; set; } = "character_default";
        public int Distance { get; set; }
        public long Score { get; set; }
        public long UtcTimestamp { get; set; }
    }

    public sealed class PlayerSettingsData
    {
        public float MusicVolume { get; set; } = 0.8f;
        public float SfxVolume { get; set; } = 0.9f;
        public bool HapticsEnabled { get; set; } = true;
        public float SwipeSensitivity { get; set; } = 1.0f;
        public string QualityPreset { get; set; } = "auto";
        public int TargetFrameRate { get; set; } = 60;
    }

    public sealed class SaveData
    {
        public const int CurrentSaveVersion = 1;

        public int SaveVersion { get; set; } = CurrentSaveVersion;
        public string Language { get; set; } = "en";
        public string SelectedCharacterId { get; set; } = "character_default";
        public Dictionary<string, string> SelectedOutfitIds { get; set; } = new Dictionary<string, string>();
        public string SelectedCompanionId { get; set; } = "persian_default";
        public List<string> SelectedCompanionCosmeticIds { get; set; } = new List<string>();
        public int SoftCurrency { get; set; }
        public List<string> UnlockedItemIds { get; set; } = new List<string>();
        public List<string> UnlockedPostcardIds { get; set; } = new List<string>();
        public Dictionary<string, int> PowerUpLevels { get; set; } = new Dictionary<string, int>();
        public int BestDistance { get; set; }
        public long BestScore { get; set; }
        public List<LocalRunEntry> LocalTopRuns { get; set; } = new List<LocalRunEntry>();
        public long LastSavedUtcTimestamp { get; set; }
        public string LastDailyMissionDate { get; set; } = string.Empty;
        public Dictionary<string, long> LifetimeStats { get; set; } = new Dictionary<string, long>();
        public Dictionary<string, int> MissionProgress { get; set; } = new Dictionary<string, int>();
        public PlayerSettingsData Settings { get; set; } = new PlayerSettingsData();

        public static SaveData CreateDefault(long utcTimestamp = 0)
        {
            return new SaveData
            {
                SaveVersion = CurrentSaveVersion,
                Language = "en",
                SelectedCharacterId = "character_default",
                SelectedCompanionId = "persian_default",
                LastSavedUtcTimestamp = utcTimestamp,
                UnlockedItemIds = new List<string> { "character_default", "persian_default" }
            };
        }
    }

    public sealed class SignedSaveEnvelope
    {
        public string PayloadJson { get; set; } = string.Empty;
        public string HmacSha256 { get; set; } = string.Empty;
    }
}
