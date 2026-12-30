using UnityEngine;

/// <summary>
/// Cinematic close-range 1v1 camera. Frames both fighters, orbits around the
/// action and adjusts distance to keep both combatants visible.
/// Assign fighter transforms in the Inspector, or name them REIGN and IRON_JAW.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class UndergroundKingsCombatCamera : MonoBehaviour
{
    [Header("Combatants")]
    public Transform fighterA;
    public Transform fighterB;
    public Vector3 focusOffset = new Vector3(0f, 1.15f, 0f);

    [Header("Cinematic framing")]
    [Range(2f, 12f)] public float distance = 7.2f;
    [Range(35f, 75f)] public float fieldOfView = 48f;
    [Range(1f, 8f)] public float height = 2.7f;
    [Range(0.1f, 12f)] public float followSmoothness = 5.5f;
    [Range(0.1f, 12f)] public float rotationSmoothness = 4.5f;
    [Range(0f, 1f)] public float sideAngle = 0.72f;

    [Header("Orbit controls")]
    public bool allowMouseOrbit = true;
    public bool allowKeyboardOrbit = true;
    public float orbitSpeed = 100f;
    public float zoomSpeed = 2f;
    public float minDistance = 4.5f;
    public float maxDistance = 10f;

    private float orbitYaw;
    private float desiredDistance;
    private Vector3 smoothPosition;
    private bool initialized;

    private void Start()
    {
        desiredDistance = distance;
        orbitYaw = 0f;
        ResolveTargets();
        var cam = GetComponent<Camera>();
        cam.fieldOfView = fieldOfView;
        cam.nearClipPlane = 0.08f;
        cam.farClipPlane = 100f;
    }

    private void LateUpdate()
    {
        ResolveTargets();
        Transform singleTarget = fighterB != null ? fighterB : fighterA;
        if (singleTarget == null) return;

        float orbitInput = 0f;
        if (allowMouseOrbit && Input.GetMouseButton(1))
            orbitInput += Input.GetAxis("Mouse X");
        if (allowKeyboardOrbit)
        {
            if (Input.GetKey(KeyCode.Q)) orbitInput -= 1f;
            if (Input.GetKey(KeyCode.E)) orbitInput += 1f;
        }
        orbitYaw += orbitInput * orbitSpeed * Time.deltaTime;

        if (allowMouseOrbit)
        {
            float scroll = Input.mouseScrollDelta.y;
            desiredDistance = Mathf.Clamp(desiredDistance - scroll * zoomSpeed, minDistance, maxDistance);
        }

        Vector3 midpoint;
        Vector3 separation;
        float framingDistance = desiredDistance;
        if (fighterA != null && fighterB != null)
        {
            Vector3 a = fighterA.position + focusOffset;
            Vector3 b = fighterB.position + focusOffset;
            midpoint = (a + b) * 0.5f;
            separation = b - a;
            float spacing = new Vector2(separation.x, separation.z).magnitude;
            framingDistance = Mathf.Clamp(desiredDistance + Mathf.Max(0f, spacing - 2.5f) * 0.48f, minDistance, maxDistance + 2f);
        }
        else
        {
            midpoint = singleTarget.position + focusOffset;
            separation = singleTarget.forward;
        }

        // Three-quarter angle keeps both fighters readable instead of looking down a straight line.
        Vector3 across = separation.sqrMagnitude > 0.01f ? Vector3.Cross(Vector3.up, separation.normalized) : Vector3.right;
        if (across.sqrMagnitude < 0.01f) across = Vector3.right;
        across.Normalize();
        Quaternion orbit = Quaternion.AngleAxis(orbitYaw, Vector3.up);
        Vector3 orbitDirection = fighterA != null && fighterB != null
            ? orbit * (across * sideAngle - separation.normalized * (1f - sideAngle) * 0.35f)
            : orbit * (-singleTarget.forward * 0.82f + across * 0.57f);
        orbitDirection.y = 0f;
        orbitDirection.Normalize();

        Vector3 desiredPosition = midpoint - orbitDirection * framingDistance + Vector3.up * height;
        if (!initialized)
        {
            smoothPosition = desiredPosition;
            initialized = true;
        }
        smoothPosition = Vector3.Lerp(smoothPosition, desiredPosition, 1f - Mathf.Exp(-followSmoothness * Time.deltaTime));
        transform.position = smoothPosition;

        Vector3 lookPoint = midpoint + Vector3.up * 0.12f;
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
