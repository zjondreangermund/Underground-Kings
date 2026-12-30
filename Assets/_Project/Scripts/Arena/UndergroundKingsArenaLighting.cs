using UnityEngine;

/// <summary>
/// Runtime-safe cinematic lighting pass for the warehouse fight stage.
/// Attach to the scene root; generated lights are rebuilt without touching imported assets.
/// </summary>
[DisallowMultipleComponent]
public sealed class UndergroundKingsArenaLighting : MonoBehaviour
{
    private const string RootName = "_UK_Cinematic_Lighting";

    [Header("Look")]
    [Range(0.5f, 2f)] public float keyIntensity = 1.35f;
    [Range(0.5f, 3f)] public float fillIntensity = 1.1f;
    [Range(0.5f, 3f)] public float rimIntensity = 1.8f;
    public Color warmKey = new Color(1f, 0.78f, 0.58f);
    public Color coolFill = new Color(0.30f, 0.55f, 1f);
    public Color redRim = new Color(1f, 0.12f, 0.08f);
    public Color blueRim = new Color(0.10f, 0.35f, 1f);
    public bool enableFog = true;

    [ContextMenu("Build / Rebuild Cinematic Lighting")]
    public void BuildLighting()
    {
        Transform old = transform.Find(RootName);
        if (old != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) DestroyImmediate(old.gameObject);
            else Destroy(old.gameObject);
#else
            Destroy(old.gameObject);
#endif
        }

        var root = new GameObject(RootName).transform;
        root.SetParent(transform, false);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.20f, 0.23f, 0.29f);
        RenderSettings.ambientEquatorColor = new Color(0.085f, 0.095f, 0.12f);
        RenderSettings.ambientGroundColor = new Color(0.025f, 0.028f, 0.035f);
        RenderSettings.ambientIntensity = 1.15f;
        RenderSettings.reflectionIntensity = 0.65f;
        RenderSettings.fog = enableFog;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.055f, 0.065f, 0.085f);
        RenderSettings.fogDensity = 0.0065f;

        CreateDirectional(root, "Warm overhead key", warmKey, keyIntensity, new Vector3(52f, -28f, 0f));
        CreatePoint(root, "Cool front fill", new Vector3(-2.8f, 4.5f, -4f), coolFill, fillIntensity * 5f, 13f);
        CreatePoint(root, "Red rear rim", new Vector3(-5.5f, 5.4f, 5.2f), redRim, rimIntensity * 5f, 11f);
        CreatePoint(root, "Blue rear rim", new Vector3(5.5f, 5.4f, 5.2f), blueRim, rimIntensity * 5f, 11f);
        CreateSpot(root, "Fight pool left", new Vector3(-3f, 7.2f, 0f), new Vector3(0f, -1f, 0.1f), warmKey, 1250f, 58f, 14f);
        CreateSpot(root, "Fight pool right", new Vector3(3f, 7.2f, 0f), new Vector3(0f, -1f, 0.1f), warmKey, 1250f, 58f, 14f);
        CreateSpot(root, "Entrance backlight", new Vector3(0f, 5.8f, 8f), new Vector3(0f, -0.45f, -1f), redRim, 950f, 52f, 12f);

        foreach (Camera cam in Camera.allCameras)
        {
            cam.allowHDR = true;
            cam.allowMSAA = true;
            cam.farClipPlane = Mathf.Max(cam.farClipPlane, 180f);
        }
    }

    private static void CreateDirectional(Transform parent, string label, Color color, float intensity, Vector3 euler)
    {
        var go = new GameObject(label);
        go.transform.SetParent(parent, false);
        go.transform.rotation = Quaternion.Euler(euler);
        var light = go.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = color;
        light.intensity = intensity;
        light.shadows = LightShadows.Soft;
    }

    private static void CreatePoint(Transform parent, string label, Vector3 position, Color color, float intensity, float range)
    {
        var go = new GameObject(label);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
    }

    private static void CreateSpot(Transform parent, string label, Vector3 position, Vector3 direction, Color color, float intensity, float angle, float range)
    {
        var go = new GameObject(label);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        var light = go.AddComponent<Light>();
        light.type = LightType.Spot;
        light.color = color;
        light.intensity = intensity;
        light.spotAngle = angle;
        light.range = range;
        light.shadows = LightShadows.Soft;
    }
}
