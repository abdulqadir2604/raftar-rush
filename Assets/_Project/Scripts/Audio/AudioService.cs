using System;

namespace RaftarRush.Audio
{
    public enum AudioChannel
    {
        Music = 0,
        Sfx = 1,
        Environment = 2,
        Ui = 3,
        Companion = 4
    }

    /// <summary>
    /// Manages channel volumes, route music crossfades, and stinger ducking (Section 8.5).
    /// </summary>
    public sealed class AudioService
    {
        private float _duckTimer;

        public float MusicVolume { get; private set; } = 0.8f;
        public float SfxVolume { get; private set; } = 0.9f;
        public bool IsMuted { get; private set; }
        public bool IsDuckingMusic => _duckTimer > 0f;
        public string ActiveMusicKey { get; private set; } = "bgm_main_menu";

        public float EffectiveMusicGain => IsMuted ? 0f : MusicVolume * (IsDuckingMusic ? 0.35f : 1.0f);
        public float EffectiveSfxGain => IsMuted ? 0f : SfxVolume;

        public void ApplySettings(float musicVolume, float sfxVolume, bool muted = false)
        {
            MusicVolume = Math.Clamp(musicVolume, 0f, 1f);
            SfxVolume = Math.Clamp(sfxVolume, 0f, 1f);
            IsMuted = muted;
        }

        public void CrossfadeMusic(string musicKey)
        {
            if (!string.IsNullOrWhiteSpace(musicKey))
            {
                ActiveMusicKey = musicKey;
            }
        }

        public void TriggerStingerWithDucking(string stingerKey, float duckDurationSeconds = 1.2f)
        {
            if (!string.IsNullOrWhiteSpace(stingerKey) && duckDurationSeconds > 0f)
            {
                _duckTimer = Math.Max(_duckTimer, duckDurationSeconds);
            }
        }

        public void Tick(float deltaTime)
        {
            if (_duckTimer > 0f && deltaTime > 0f)
            {
                _duckTimer = Math.Max(0f, _duckTimer - deltaTime);
            }
        }
    }
}
