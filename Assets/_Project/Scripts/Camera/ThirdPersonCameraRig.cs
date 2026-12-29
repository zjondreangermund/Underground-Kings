using UnityEngine;

namespace UndergroundKings
{
    /// <summary>
    /// Lightweight prototype follow/orbit camera. Production camera can move to
    /// Cinemachine after the package baseline is installed in the Unity Editor.
    /// </summary>
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 focusOffset = new Vector3(0f, 1.45f, 0f);
        [SerializeField] private float distance = 4.2f;
        [SerializeField] private float sensitivity = 2.5f;
        [SerializeField] private float followSharpness = 12f;
        [SerializeField] private float minPitch = -15f;
        [SerializeField] private float maxPitch = 65f;

        private float yaw;
        private float pitch = 18f;

        private void LateUpdate()
        {
            if (target == null) return;

            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + focusOffset;
            Vector3 desiredPosition = focus - rotation * Vector3.forward * distance;

            transform.position = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            transform.rotation = rotation;
        }

        public void SetTarget(Transform newTarget) => target = newTarget;
    }
}
