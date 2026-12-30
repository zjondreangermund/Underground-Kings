using UnityEngine;

/// <summary>
/// Stable arena-relative 1v1 camera. Uses a world-space three-quarter angle
/// so imported stage orientation and fighter facing cannot swing the camera
/// behind a wall. Frames both fighters when available and one fighter for solo tests.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class UndergroundKingsCombatCamera : MonoBehaviour
{
    [Header("Combatants")]
    public Transform fighterA;
    public Transform fighterB;
    public Vector3 focusOffset = new Vector3(0f, 1.15f, 0f);

    [Header("Camera framing")]
    [Range(4f, 14f)] public float distance = 9f;
    [Range(35f, 75f)] public float fieldOfView = 52f;
    [Range(1.5f, 6f)] public float height = 3.2f;
    [Range(0.1f, 12f)] public float followSmoothness = 7f;
    [Range(0.1f, 12f)] public float rotationSmoothness = 8f;
    [Tooltip("Fixed direction from the combatants toward the camera, in world space.")]
    public Vector3 cameraSideDirection = new Vector3(0.38f, 0f, -1f);

    [Header("Test controls")]
    public bool allowOrbit = true;
    public float orbitSpeed = 90f;
    public float zoomSpeed = 2f;
    public float minDistance = 5f;
    public float maxDistance = 14f;

    private float yaw;
    private float targetDistance;
    private Vector3 smoothPosition;
    private bool initialized;

    private void OnEnable()
    {
        targetDistance = distance;
        var cam = GetComponent<Camera>();
        cam.fieldOfView = fieldOfView;
        cam.nearClipPlane = 0.08f;
        cam.farClipPlane = 250f;
    }

    private void LateUpdate()
    {
        ResolveTargets();
        Transform primary = fighterB != null ? fighterB : fighterA;
        if (primary == null) return;

        if (allowOrbit && Input.GetMouseButton(1))
            yaw += Input.GetAxis("Mouse X") * orbitSpeed * Time.deltaTime;
        if (allowOrbit)
        {
            if (Input.GetKey(KeyCode.Q)) yaw -= orbitSpeed * Time.deltaTime;
            if (Input.GetKey(KeyCode.E)) yaw += orbitSpeed * Time.deltaTime;
            targetDistance = Mathf.Clamp(targetDistance - Input.mouseScrollDelta.y * zoomSpeed, minDistance, maxDistance);
        }

        Vector3 midpoint = primary.position + focusOffset;
        float pairDistance = 0f;
        if (fighterA != null && fighterB != null)
        {
            Vector3 a = fighterA.position + focusOffset;
            Vector3 b = fighterB.position + focusOffset;
            midpoint = (a + b) * 0.5f;
            pairDistance = Vector3.Distance(a, b);
        }

        float framedDistance = Mathf.Clamp(targetDistance + Mathf.Max(0f, pairDistance - 2.5f) * 0.65f, minDistance, maxDistance + 2f);
        Vector3 flatDirection = cameraSideDirection;
        flatDirection.y = 0f;
        if (flatDirection.sqrMagnitude < 0.01f) flatDirection = new Vector3(0.35f, 0f, -1f);
        flatDirection.Normalize();
        flatDirection = Quaternion.AngleAxis(yaw, Vector3.up) * flatDirection;

        Vector3 desiredPosition = midpoint + flatDirection * framedDistance + Vector3.up * height;
        if (!initialized)
        {
            smoothPosition = desiredPosition;
            initialized = true;
        }
        smoothPosition = Vector3.Lerp(smoothPosition, desiredPosition, 1f - Mathf.Exp(-followSmoothness * Time.deltaTime));
        transform.position = smoothPosition;

        Vector3 lookPoint = midpoint + Vector3.up * 0.1f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, 1f - Mathf.Exp(-rotationSmoothness * Time.deltaTime));
    }

    private void ResolveTargets()
    {
        if (fighterA == null)
        {
            GameObject go = GameObject.Find("REIGN");
            if (go == null) go = GameObject.Find("REIGN_Spawn");
            if (go != null) fighterA = go.transform;
        }
        if (fighterB == null)
        {
            GameObject go = GameObject.Find("IRON JAW");
            if (go == null) go = GameObject.Find("IRON_JAW");
            if (go == null) go = GameObject.Find("IRON_JAW_Spawn");
            if (go != null) fighterB = go.transform;
        }
    }
}
