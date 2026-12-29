using System;
using RaftarRush.Audio;
using RaftarRush.Localization;
using RaftarRush.Save;

namespace RaftarRush.Core
{
    public sealed class SettingsService
    {
        private readonly ISaveService _saveService;
        private readonly AudioService _audioService;
        private readonly LocalizationService _localizationService;

        public PlayerSettingsData Current => _saveService.Current.Settings;
        public string Language => _saveService.Current.Language;

        public SettingsService(
            ISaveService saveService,
            AudioService audioService,
            LocalizationService localizationService)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            _audioService = audioService;
            _localizationService = localizationService;
            ApplyAll();
        }

        public void SetLanguage(string languageCode)
        {
            _saveService.Current.Language = string.IsNullOrWhiteSpace(languageCode) ? "en" : languageCode.ToLowerInvariant();
            _localizationService?.SetLanguage(_saveService.Current.Language);
            _saveService.Save(_saveService.Current);
        }

        public void SetAudio(float musicVolume, float sfxVolume)
        {
            Current.MusicVolume = Math.Clamp(musicVolume, 0f, 1f);
            Current.SfxVolume = Math.Clamp(sfxVolume, 0f, 1f);
            _audioService?.ApplySettings(Current.MusicVolume, Current.SfxVolume);
            _saveService.Save(_saveService.Current);
        }

        public void SetSwipeSensitivity(float sensitivity)
        {
            Current.SwipeSensitivity = Math.Clamp(sensitivity, 0.3f, 2.5f);
            _saveService.Save(_saveService.Current);
        }

        public void SetQuality(string preset, int targetFrameRate)
        {
            Current.QualityPreset = string.IsNullOrWhiteSpace(preset) ? "auto" : preset.ToLowerInvariant();
            Current.TargetFrameRate = targetFrameRate == 30 ? 30 : 60;
            _saveService.Save(_saveService.Current);
        }

        public void ApplyAll()
        {
            _localizationService?.SetLanguage(_saveService.Current.Language);
            _audioService?.ApplySettings(Current.MusicVolume, Current.SfxVolume);
        }
    }
}
