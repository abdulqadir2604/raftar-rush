using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RaftarRush.Save
{
    public interface ISaveService
    {
        SaveData Current { get; }
        SaveData Load();
        bool Save(SaveData data);
        bool ShouldResetDailyMissions(string currentLocalDateIso, long currentUtcTimestamp);
        void RecordRunResult(string characterId, int distance, long score, int coinsEarned, long utcTimestamp);
    }

    /// <summary>
    /// Offline-first atomic save service with backup, HMAC-SHA256 tamper detection,
    /// schema migration, and monotonic timestamp clamping for daily mission resets.
    /// </summary>
    public sealed class SaveService : ISaveService
    {
        private readonly string _savePath;
        private readonly string _backupPath;
        private readonly byte[] _hmacKey;
        private readonly JsonSerializerOptions _jsonOptions;

        public SaveData Current { get; private set; }

        public SaveService(string saveDirectory, string deviceSecretSalt = "RaftarRush_Offline_V1")
        {
            if (string.IsNullOrWhiteSpace(saveDirectory))
            {
                throw new ArgumentException("Save directory cannot be empty.", nameof(saveDirectory));
            }

            Directory.CreateDirectory(saveDirectory);
            _savePath = Path.Combine(saveDirectory, "player_save.json");
            _backupPath = Path.Combine(saveDirectory, "player_save.bak.json");
            _hmacKey = SHA256.HashData(Encoding.UTF8.GetBytes(deviceSecretSalt));
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            Current = SaveData.CreateDefault();
        }

        public SaveData Load()
        {
            if (TryLoadFromFile(_savePath, out var primary))
            {
                Current = MigrateAndSanitize(primary);
                return Current;
            }

            if (TryLoadFromFile(_backupPath, out var backup))
            {
                Current = MigrateAndSanitize(backup);
                Save(Current);
                return Current;
            }

            Current = SaveData.CreateDefault(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            return Current;
        }

        public bool Save(SaveData data)
        {
            if (data == null)
            {
                return false;
            }

            data = MigrateAndSanitize(data);
            long nowUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (nowUtc > data.LastSavedUtcTimestamp)
            {
                data.LastSavedUtcTimestamp = nowUtc;
            }

            try
            {
                string payloadJson = JsonSerializer.Serialize(data, _jsonOptions);
                var envelope = new SignedSaveEnvelope
                {
                    PayloadJson = payloadJson,
                    HmacSha256 = ComputeHmac(payloadJson)
                };
                string envelopeJson = JsonSerializer.Serialize(envelope, _jsonOptions);

                string tempPath = _savePath + ".tmp";
                File.WriteAllText(tempPath, envelopeJson, Encoding.UTF8);

                if (File.Exists(_savePath))
                {
                    File.Copy(_savePath, _backupPath, overwrite: true);
                }

                File.Move(tempPath, _savePath, overwrite: true);
                Current = data;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ShouldResetDailyMissions(string currentLocalDateIso, long currentUtcTimestamp)
        {
            if (string.IsNullOrWhiteSpace(currentLocalDateIso))
            {
                return false;
            }

            // Clamp against clock rollback so changing device time backwards cannot re-trigger daily resets.
            if (currentUtcTimestamp < Current.LastSavedUtcTimestamp)
            {
                return false;
            }

            if (string.Equals(Current.LastDailyMissionDate, currentLocalDateIso, StringComparison.Ordinal))
            {
                return false;
            }

            return string.Compare(currentLocalDateIso, Current.LastDailyMissionDate, StringComparison.Ordinal) > 0
                || string.IsNullOrEmpty(Current.LastDailyMissionDate);
        }

        public void RecordRunResult(string characterId, int distance, long score, int coinsEarned, long utcTimestamp)
        {
            if (distance < 0) distance = 0;
            if (score < 0) score = 0;
            if (coinsEarned < 0) coinsEarned = 0;

            Current.SoftCurrency += coinsEarned;
            if (distance > Current.BestDistance) Current.BestDistance = distance;
            if (score > Current.BestScore) Current.BestScore = score;

            Current.LocalTopRuns.Add(new LocalRunEntry
            {
                CharacterId = string.IsNullOrWhiteSpace(characterId) ? Current.SelectedCharacterId : characterId,
                Distance = distance,
                Score = score,
                UtcTimestamp = utcTimestamp
            });

            Current.LocalTopRuns.Sort((a, b) => b.Score.CompareTo(a.Score));
            if (Current.LocalTopRuns.Count > 5)
            {
                Current.LocalTopRuns.RemoveRange(5, Current.LocalTopRuns.Count - 5);
            }

            Save(Current);
        }

        private bool TryLoadFromFile(string path, out SaveData data)
        {
            data = null;
            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                string raw = File.ReadAllText(path, Encoding.UTF8);
                var envelope = JsonSerializer.Deserialize<SignedSaveEnvelope>(raw, _jsonOptions);
                if (envelope == null || string.IsNullOrEmpty(envelope.PayloadJson))
                {
                    return false;
                }

                string expectedHmac = ComputeHmac(envelope.PayloadJson);
                if (!CryptographicOperations.FixedTimeEquals(
                        Encoding.UTF8.GetBytes(expectedHmac),
                        Encoding.UTF8.GetBytes(envelope.HmacSha256 ?? string.Empty)))
                {
                    return false;
                }

                data = JsonSerializer.Deserialize<SaveData>(envelope.PayloadJson, _jsonOptions);
                return data != null;
            }
            catch
            {
                return false;
            }
        }

        private static SaveData MigrateAndSanitize(SaveData data)
        {
            if (data.SaveVersion < 1)
            {
                data.SaveVersion = SaveData.CurrentSaveVersion;
            }

            data.SelectedOutfitIds ??= new System.Collections.Generic.Dictionary<string, string>();
            data.SelectedCompanionCosmeticIds ??= new System.Collections.Generic.List<string>();
            data.UnlockedItemIds ??= new System.Collections.Generic.List<string>();
            data.UnlockedPostcardIds ??= new System.Collections.Generic.List<string>();
            data.PowerUpLevels ??= new System.Collections.Generic.Dictionary<string, int>();
            data.LocalTopRuns ??= new System.Collections.Generic.List<LocalRunEntry>();
            data.LifetimeStats ??= new System.Collections.Generic.Dictionary<string, long>();
            data.MissionProgress ??= new System.Collections.Generic.Dictionary<string, int>();
            data.Settings ??= new PlayerSettingsData();

            if (data.SoftCurrency < 0) data.SoftCurrency = 0;
            if (data.BestDistance < 0) data.BestDistance = 0;
            if (data.BestScore < 0) data.BestScore = 0;
            if (data.Settings.SwipeSensitivity < 0.3f) data.Settings.SwipeSensitivity = 0.3f;
            if (data.Settings.SwipeSensitivity > 2.5f) data.Settings.SwipeSensitivity = 2.5f;

            return data;
        }

        private string ComputeHmac(string payload)
        {
            using var hmac = new HMACSHA256(_hmacKey);
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash);
        }
    }
}
