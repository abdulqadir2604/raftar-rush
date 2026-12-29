#if UNITY_5_3_OR_NEWER
using RaftarRush.Input;
using UnityEngine;

namespace RaftarRush.Gameplay
{
    /// <summary>
    /// Unity MonoBehaviour bridge for PlayerMovementModel.
    /// Keeps the player near world origin while TrackSegmentManager moves segments toward the player.
    /// </summary>
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement Tuning")]
        [SerializeField] private float laneWidth = 2.6f;
        [SerializeField] private float laneChangeDuration = 0.14f;
        [SerializeField] private float jumpDuration = 0.58f;
        [SerializeField] private float jumpHeight = 2.1f;
        [SerializeField] private float slideDuration = 0.60f;
        [SerializeField] private float baseForwardSpeed = 12.0f;
        [SerializeField] private float maxForwardSpeed = 26.0f;

        [Header("Colliders")]
        [SerializeField] private CapsuleCollider bodyCollider;
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float slidingHeight = 0.85f;

        private PlayerMovementModel _model;

        public PlayerMovementModel Model => _model;
        public float CurrentSpeed => _model?.CurrentSpeed ?? baseForwardSpeed;

        private void Awake()
        {
            _model = new PlayerMovementModel(new PlayerMovementConfig
            {
                LaneWidth = laneWidth,
                LaneChangeDuration = laneChangeDuration,
                JumpDuration = jumpDuration,
                JumpHeight = jumpHeight,
                SlideDuration = slideDuration,
                BaseForwardSpeed = baseForwardSpeed,
                MaxForwardSpeed = maxForwardSpeed
            });
        }

        public void BeginRun()
        {
            _model.Reset();
            _model.StartRun();
        }

        public void HandleSwipe(SwipeDirection direction)
        {
            _model.QueueInput(direction);
        }

        private void Update()
        {
            _model.Tick(Time.deltaTime);
            transform.localPosition = new Vector3(_model.CurrentX, _model.CurrentY, 0f);

            if (bodyCollider != null)
            {
                float targetHeight = _model.IsSliding ? slidingHeight : standingHeight;
                bodyCollider.height = targetHeight;
                bodyCollider.center = new Vector3(0f, targetHeight * 0.5f, 0f);
            }
        }
    }
}
#endif
