#if UNITY_5_3_OR_NEWER
using UnityEngine;

namespace RaftarRush.Gameplay
{
    /// <summary>
    /// Primary gameplay camera with damped vertical follow, forward look-ahead,
    /// and subtle speed-based FOV scaling (Section 5.3 & 10.2).
    /// </summary>
    public sealed class CameraFollowController : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -6.5f);
        [SerializeField] private float lateralFollowFactor = 0.55f;
        [SerializeField] private float verticalDampSpeed = 8.0f;
        [SerializeField] private float baseFov = 60f;
        [SerializeField] private float maxSpeedFov = 68f;

        private float _currentY;

        private void LateUpdate()
        {
            if (player == null)
            {
                return;
            }

            Vector3 playerPos = player.transform.position;
            _currentY = Mathf.Lerp(_currentY, playerPos.y, Time.deltaTime * verticalDampSpeed);

            Vector3 desired = new Vector3(
                playerPos.x * lateralFollowFactor + offset.x,
                _currentY + offset.y,
                offset.z);

            transform.position = desired;
            transform.LookAt(new Vector3(playerPos.x * 0.35f, _currentY + 1.2f, 8.0f));

            if (targetCamera != null)
            {
                float speedT = Mathf.InverseLerp(12f, 26f, player.CurrentSpeed);
                targetCamera.fieldOfView = Mathf.Lerp(baseFov, maxSpeedFov, speedT);
            }
        }
    }
}
#endif
