using System;

namespace RaftarRush.Core
{
    public sealed class ScoreService
    {
        private float _distanceAccumulator;
        private float _scoreAccumulator;

        public int DistanceMeters { get; private set; }
        public long Score { get; private set; }
        public int CoinsCollected { get; private set; }
        public int BaseMultiplier { get; set; } = 1;

        public void Reset()
        {
            _distanceAccumulator = 0f;
            _scoreAccumulator = 0f;
            DistanceMeters = 0;
            Score = 0;
            CoinsCollected = 0;
        }

        public void AdvanceDistance(float meters, bool isScoreMultiplierActive)
        {
            if (meters <= 0f)
            {
                return;
            }

            _distanceAccumulator += meters;
            DistanceMeters = (int)Math.Floor(_distanceAccumulator);

            int activeMult = isScoreMultiplierActive ? BaseMultiplier * 2 : BaseMultiplier;
            _scoreAccumulator += meters * activeMult * 10f;
            Score = (long)Math.Floor(_scoreAccumulator);
        }

        public void AddCoins(int amount)
        {
            if (amount > 0)
            {
                CoinsCollected += amount;
            }
        }

        public void AddNearMissBonus(int bonusPoints = 50)
        {
            if (bonusPoints > 0)
            {
                _scoreAccumulator += bonusPoints * BaseMultiplier;
                Score = (long)Math.Floor(_scoreAccumulator);
            }
        }
    }
}
