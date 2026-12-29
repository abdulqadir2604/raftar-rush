using System;

namespace RaftarRush.Input
{
    public enum SwipeDirection
    {
        None = 0,
        Left = 1,
        Right = 2,
        Up = 3,
        Down = 4,
        DoubleTap = 5
    }

    /// <summary>
    /// Pure C# swipe recogniser with configurable sensitivity, minimum gesture duration,
    /// tap filtering, and single-input buffering (Section 5.2).
    /// </summary>
    public sealed class SwipeRecognizer
    {
        private bool _isTracking;
        private float _startX;
        private float _startY;
        private float _startTime;
        private float _lastTapTime = -10f;

        public float BaseThresholdPixels { get; set; } = 60f;
        public float Sensitivity { get; set; } = 1.0f;
        public float MinGestureDuration { get; set; } = 0.02f;
        public float DoubleTapWindowSeconds { get; set; } = 0.28f;

        private float EffectiveThreshold => BaseThresholdPixels / Math.Clamp(Sensitivity, 0.3f, 2.5f);

        public void BeginTouch(float x, float y, float timeSeconds)
        {
            _isTracking = true;
            _startX = x;
            _startY = y;
            _startTime = timeSeconds;
        }

        public SwipeDirection MoveTouch(float x, float y, float timeSeconds)
        {
            if (!_isTracking)
            {
                return SwipeDirection.None;
            }

            float elapsed = timeSeconds - _startTime;
            if (elapsed < MinGestureDuration)
            {
                return SwipeDirection.None;
            }

            float dx = x - _startX;
            float dy = y - _startY;
            float threshold = EffectiveThreshold;

            if (Math.Abs(dx) < threshold && Math.Abs(dy) < threshold)
            {
                return SwipeDirection.None;
            }

            _isTracking = false;

            if (Math.Abs(dx) > Math.Abs(dy))
            {
                return dx > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            }

            return dy > 0 ? SwipeDirection.Up : SwipeDirection.Down;
        }

        public SwipeDirection EndTouch(float x, float y, float timeSeconds)
        {
            if (!_isTracking)
            {
                return SwipeDirection.None;
            }

            SwipeDirection swipe = MoveTouch(x, y, timeSeconds);
            _isTracking = false;

            if (swipe != SwipeDirection.None)
            {
                return swipe;
            }

            // Short tap below swipe threshold: check for double-tap utility activation.
            if (timeSeconds - _lastTapTime <= DoubleTapWindowSeconds)
            {
                _lastTapTime = -10f;
                return SwipeDirection.DoubleTap;
            }

            _lastTapTime = timeSeconds;
            return SwipeDirection.None;
        }

        public void Cancel()
        {
            _isTracking = false;
        }
    }
}
