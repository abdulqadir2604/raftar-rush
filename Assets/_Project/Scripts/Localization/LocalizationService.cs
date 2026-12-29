using System;
using System.Collections.Generic;
using System.Text.Json;

namespace RaftarRush.Localization
{
    public sealed class LocalizationService
    {
        private readonly Dictionary<string, Dictionary<string, string>> _tables =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        public string CurrentLanguage { get; private set; } = "en";
        public bool IsRightToLeft => string.Equals(CurrentLanguage, "ur", StringComparison.OrdinalIgnoreCase);

        public void LoadTableFromJson(string languageCode, string json)
        {
            if (string.IsNullOrWhiteSpace(languageCode) || string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            if (parsed != null)
            {
                _tables[languageCode] = parsed;
            }
        }

        public void SetLanguage(string languageCode)
        {
            if (!string.IsNullOrWhiteSpace(languageCode))
            {
                CurrentLanguage = languageCode.ToLowerInvariant();
            }
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            if (_tables.TryGetValue(CurrentLanguage, out var table) && table.TryGetValue(key, out var value))
            {
                return value;
            }

            if (_tables.TryGetValue("en", out var fallback) && fallback.TryGetValue(key, out var enValue))
            {
                return enValue;
            }

            return key;
        }
    }
}
