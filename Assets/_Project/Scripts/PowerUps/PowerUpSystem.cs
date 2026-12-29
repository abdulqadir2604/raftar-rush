using System;
using System.Collections.Generic;

namespace RaftarRush.PowerUps
{
    public enum PowerUpType
    {
        CoinMagnet = 0,
        ScoreMultiplier = 1,
        PatangGlide = 2,
        Hoverboard = 3,
        ChaiRush = 4,
        CoinBoost = 5
    }

    /// <summary>
    /// Manages timed power-up effects and coin-only Levels 1-5 duration upgrades (Section 5.7).
    /// </summary>
    public sealed class PowerUpSystem
    {
        public const int MaxUpgradeLevel = 5;

        private readonly Dictionary<PowerUpType, float> _activeTimers = new Dictionary<PowerUpType, float>();
        private readonly Dictionary<PowerUpType, int> _upgradeLevels = new Dictionary<PowerUpType, int>();

        public event Action<PowerUpType, float> OnPowerUpActivated;
        public event Action<PowerUpType> OnPowerUpExpired;

        public PowerUpSystem(IDictionary<string, int> savedLevels = null)
        {
            foreach (PowerUpType type in Enum.GetValues(typeof(PowerUpType)))
            {
                int level = 1;
                if (savedLevels != null && savedLevels.TryGetValue(type.ToString(), out int saved))
                {
                    level = Math.Clamp(saved, 1, MaxUpgradeLevel);
                }

                _upgradeLevels[type] = level;
            }
        }

        public int GetLevel(PowerUpType type) => _upgradeLevels.TryGetValue(type, out int lvl) ? lvl : 1;

        public int GetUpgradeCost(PowerUpType type)
        {
            int level = GetLevel(type);
            if (level >= MaxUpgradeLevel)
            {
                return 0;
            }

            // Fair coin-only scaling: 250, 600, 1200, 2200
            return level switch
            {
                1 => 250,
                2 => 600,
                3 => 1200,
                4 => 2200,
                _ => 0
            };
        }

        public bool TryUpgradeWithCoins(PowerUpType type, ref int softCurrency)
        {
            int level = GetLevel(type);
            if (level >= MaxUpgradeLevel)
            {
                return false;
            }

            int cost = GetUpgradeCost(type);
            if (softCurrency < cost)
            {
                return false;
            }

            softCurrency -= cost;
            _upgradeLevels[type] = level + 1;
            return true;
        }

        public float GetDuration(PowerUpType type)
        {
            int level = GetLevel(type);
            float baseSeconds = type switch
            {
                PowerUpType.CoinMagnet => 8.0f,
                PowerUpType.ScoreMultiplier => 10.0f,
                PowerUpType.PatangGlide => 6.0f,
                PowerUpType.Hoverboard => 12.0f,
                PowerUpType.ChaiRush => 5.0f,
                PowerUpType.CoinBoost => 0.0f, // Instant currency pickup
                _ => 6.0f
            };

            return baseSeconds > 0f ? baseSeconds + (level - 1) * 1.5f : 0f;
        }

        public void Activate(PowerUpType type)
        {
            float duration = GetDuration(type);
            if (duration <= 0f)
            {
                OnPowerUpActivated?.Invoke(type, 0f);
                return;
            }

            _activeTimers[type] = duration;
            OnPowerUpActivated?.Invoke(type, duration);
        }

        public bool IsActive(PowerUpType type) => _activeTimers.TryGetValue(type, out float t) && t > 0f;

        public bool ConsumeHoverboardShield()
        {
            if (!IsActive(PowerUpType.Hoverboard))
            {
                return false;
            }

            _activeTimers.Remove(PowerUpType.Hoverboard);
            OnPowerUpExpired?.Invoke(PowerUpType.Hoverboard);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || _activeTimers.Count == 0)
            {
                return;
            }

            var expired = new List<PowerUpType>();
            var keys = new List<PowerUpType>(_activeTimers.Keys);
            foreach (var key in keys)
            {
                float remaining = _activeTimers[key] - deltaTime;
                if (remaining <= 0f)
                {
                    expired.Add(key);
                }
                else
                {
                    _activeTimers[key] = remaining;
                }
            }

            foreach (var key in expired)
            {
                _activeTimers.Remove(key);
                OnPowerUpExpired?.Invoke(key);
            }
        }
    }
}
