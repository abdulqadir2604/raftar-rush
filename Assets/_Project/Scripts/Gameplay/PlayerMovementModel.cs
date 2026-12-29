using System;
using RaftarRush.Input;

namespace RaftarRush.Gameplay
{
    public enum PlayerMovementState
    {
        Ready = 0,
        Running = 1,
        Jumping = 2,
        Sliding = 3,
        LaneChanging = 4,
        Stunned = 5,
        Reviving = 6,
        Dead = 7,
        Paused = 8
    }

    public sealed class PlayerMovementConfig
    {
        public float LaneWidth { get; set; } = 2.6f;
        public float LaneChangeDuration { get; set; } = 0.14f;
        public float JumpDuration { get; set; } = 0.58f;
        public float JumpHeight { get; set; } = 2.1f;
        public float SlideDuration { get; set; } = 0.60f;
        public float StumbleRecoveryWindow { get; set; } = 4.0f;
        public float InputBufferLifetime { get; set; } = 0.18f;
        public float BaseForwardSpeed { get; set; } = 12.0f;
        public float MaxForwardSpeed { get; set; } = 26.0f;
        public float SpeedAccelerationPerSecond { get; set; } = 0.12f;
    }

    /// <summary>
    /// Pure C# 3-lane player movement state machine with input buffering,
    /// glancing-stumble pursuer recovery, and pause/revive handling (Section 5.3).
    /// </summary>
    public sealed class PlayerMovementModel
    {
        private readonly PlayerMovementConfig _config;

        private PlayerMovementState _stateBeforePause = PlayerMovementState.Running;
        private float _stateTimer;
        private float _laneTransitionTimer;
        private float _startLaneX;
        private float _targetLaneX;
        private float _stumbleRecoveryTimer;

        private SwipeDirection _bufferedInput = SwipeDirection.None;
        private float _bufferTimer;

        public PlayerMovementState State { get; private set; } = PlayerMovementState.Ready;
        public int CurrentLane { get; private set; } = 1; // 0 = Left, 1 = Center, 2 = Right
        public float CurrentX { get; private set; }
        public float CurrentY { get; private set; }
        public float CurrentSpeed { get; private set; }
        public bool IsPursuerClose => _stumbleRecoveryTimer > 0f;
        public bool IsSliding => State == PlayerMovementState.Sliding;
        public bool IsJumping => State == PlayerMovementState.Jumping;

        public PlayerMovementModel(PlayerMovementConfig config = null)
        {
            _config = config ?? new PlayerMovementConfig();
            Reset();
        }

        public void Reset()
        {
            State = PlayerMovementState.Ready;
            CurrentLane = 1;
            CurrentX = 0f;
            CurrentY = 0f;
            _startLaneX = 0f;
            _targetLaneX = 0f;
            _stateTimer = 0f;
            _laneTransitionTimer = 0f;
            _stumbleRecoveryTimer = 0f;
            _bufferedInput = SwipeDirection.None;
            _bufferTimer = 0f;
            CurrentSpeed = _config.BaseForwardSpeed;
        }

        public void StartRun()
        {
            if (State == PlayerMovementState.Ready)
            {
                State = PlayerMovementState.Running;
            }
        }

        public void Pause()
        {
            if (State == PlayerMovementState.Paused || State == PlayerMovementState.Dead)
            {
                return;
            }

            _stateBeforePause = State;
            State = PlayerMovementState.Paused;
        }

        public void Resume()
        {
            if (State == PlayerMovementState.Paused)
            {
                State = _stateBeforePause;
            }
        }

        public void QueueInput(SwipeDirection direction)
        {
            if (direction == SwipeDirection.None || State == PlayerMovementState.Dead || State == PlayerMovementState.Paused)
            {
                return;
            }

            if (!TryExecuteInput(direction))
            {
                _bufferedInput = direction;
                _bufferTimer = _config.InputBufferLifetime;
            }
        }

        public void OnGlancingCollision()
        {
            if (State == PlayerMovementState.Dead || State == PlayerMovementState.Reviving)
            {
                return;
            }

            if (_stumbleRecoveryTimer > 0f)
            {
                State = PlayerMovementState.Dead;
                return;
            }

            _stumbleRecoveryTimer = _config.StumbleRecoveryWindow;
            State = PlayerMovementState.Stunned;
            _stateTimer = 0.28f;
        }

        public void OnLethalCollision()
        {
            if (State == PlayerMovementState.Reviving)
            {
                return;
            }

            State = PlayerMovementState.Dead;
        }

        public void Revive()
        {
            if (State != PlayerMovementState.Dead)
            {
                return;
            }

            _stumbleRecoveryTimer = 0f;
            CurrentY = 0f;
            State = PlayerMovementState.Reviving;
            _stateTimer = 1.2f;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || State == PlayerMovementState.Ready || State == PlayerMovementState.Paused || State == PlayerMovementState.Dead)
            {
                return;
            }

            CurrentSpeed = Math.Min(_config.MaxForwardSpeed, CurrentSpeed + _config.SpeedAccelerationPerSecond * deltaTime);

            if (_stumbleRecoveryTimer > 0f)
            {
                _stumbleRecoveryTimer = Math.Max(0f, _stumbleRecoveryTimer - deltaTime);
            }

            // Vertical / state timers (advance before consuming buffered input so recovery transitions can fire queued actions)
            if (_stateTimer > 0f)
            {
                _stateTimer -= deltaTime;
                if (State == PlayerMovementState.Jumping)
                {
                    float progress = 1f - Math.Max(0f, _stateTimer) / _config.JumpDuration;
                    CurrentY = 4f * _config.JumpHeight * progress * (1f - progress);
                }

                if (_stateTimer <= 0f)
                {
                    CurrentY = 0f;
                    State = PlayerMovementState.Running;
                }
            }
            else if (State == PlayerMovementState.LaneChanging && _laneTransitionTimer <= 0f)
            {
                State = PlayerMovementState.Running;
            }

            if (_bufferTimer > 0f)
            {
                _bufferTimer -= deltaTime;
                if (_bufferedInput != SwipeDirection.None && TryExecuteInput(_bufferedInput))
                {
                    _bufferedInput = SwipeDirection.None;
                    _bufferTimer = 0f;
                }
                else if (_bufferTimer <= 0f)
                {
                    _bufferedInput = SwipeDirection.None;
                }
            }

            // Smooth lane interpolation
            if (_laneTransitionTimer > 0f)
            {
                _laneTransitionTimer = Math.Max(0f, _laneTransitionTimer - deltaTime);
                float t = 1f - (_laneTransitionTimer / _config.LaneChangeDuration);
                float eased = t * (2f - t);
                CurrentX = _startLaneX + (_targetLaneX - _startLaneX) * eased;
            }
            else
            {
                CurrentX = (CurrentLane - 1) * _config.LaneWidth;
            }
        }

        private bool TryExecuteInput(SwipeDirection direction)
        {
            switch (direction)
            {
                case SwipeDirection.Left:
                    return TryShiftLane(-1);
                case SwipeDirection.Right:
                    return TryShiftLane(1);
                case SwipeDirection.Up:
                    if (State == PlayerMovementState.Jumping || State == PlayerMovementState.Stunned)
                    {
                        return false;
                    }

                    State = PlayerMovementState.Jumping;
                    _stateTimer = _config.JumpDuration;
                    return true;
                case SwipeDirection.Down:
                    if (State == PlayerMovementState.Sliding || State == PlayerMovementState.Stunned)
                    {
                        return false;
                    }

                    // Fast-fall if currently jumping
                    CurrentY = 0f;
                    State = PlayerMovementState.Sliding;
                    _stateTimer = _config.SlideDuration;
                    return true;
                default:
                    return false;
            }
        }

        private bool TryShiftLane(int delta)
        {
            int nextLane = CurrentLane + delta;
            if (nextLane < 0 || nextLane > 2)
            {
                return false;
            }

            CurrentLane = nextLane;
            _startLaneX = CurrentX;
            _targetLaneX = (CurrentLane - 1) * _config.LaneWidth;
            _laneTransitionTimer = _config.LaneChangeDuration;

            if (State == PlayerMovementState.Running)
            {
                State = PlayerMovementState.LaneChanging;
            }

            return true;
        }
    }
}
