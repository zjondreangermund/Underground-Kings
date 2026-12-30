using UnityEngine;

/// <summary>
/// Creates a clean, measurable combat test space for the first local fighter tests.
/// This is intentionally a temporary structural blockout: replace the generated
/// floor, boundary and lighting with production warehouse assets as they arrive.
/// </summary>
[DisallowMultipleComponent]
public sealed class UndergroundKingsTestArena : MonoBehaviour
{
    [Header("Arena dimensions (metres)")]
    [Min(6f)] public float floorWidth = 16f;
    [Min(6f)] public float floorLength = 20f;
    [Min(0.1f)] public float floorThickness = 0.25f;
    [Min(0f)] public float boundaryInset = 1.25f;

    [Header("Visuals")]
    public Color floorColor = new Color(0.12f, 0.13f, 0.14f);
    public Color boundaryColor = new Color(0.72f, 0.12f, 0.08f);
    public Color wallColor = new Color(0.20f, 0.21f, 0.22f);
    public bool createPerimeterWalls = true;
    public bool createLighting = true;

    [Header("Spawn points")]
    public Vector3 reignSpawn = new Vector3(-3f, 0f, 0f);
    public Vector3 ironJawSpawn = new Vector3(3f, 0f, 0f);

    private const string GeneratedRootName = "_Generated_Test_Arena";

    [ContextMenu("Build / Rebuild Test Arena")]
    public void BuildArena()
    {
        Transform old = transform.Find(GeneratedRootName);
        if (old != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) DestroyImmediate(old.gameObject);
            else Destroy(old.gameObject);
#else
            Destroy(old.gameObject);
#endif
        }

        var root = new GameObject(GeneratedRootName).transform;
        root.SetParent(transform, false);

        Material floorMat = MakeMaterial("MAT_TestArena_Floor", floorColor);
        Material boundaryMat = MakeMaterial("MAT_TestArena_Boundary", boundaryColor);
        Material wallMat = MakeMaterial("MAT_TestArena_Walls", wallColor);

        CreateCube(root, "Combat Floor", new Vector3(0f, -floorThickness * .5f, 0f),
            new Vector3(floorWidth, floorThickness, floorLength), floorMat);

        float lineHeight = 0.025f;
        float lineWidth = 0.10f;
        float halfW = floorWidth * .5f - boundaryInset;
        float halfL = floorLength * .5f - boundaryInset;
        CreateCube(root, "Boundary Front", new Vector3(0f, lineHeight * .5f, halfL),
            new Vector3(halfW * 2f, lineHeight, lineWidth), boundaryMat);
        CreateCube(root, "Boundary Back", new Vector3(0f, lineHeight * .5f, -halfL),
            new Vector3(halfW * 2f, lineHeight, lineWidth), boundaryMat);
        CreateCube(root, "Boundary Left", new Vector3(-halfW, lineHeight * .5f, 0f),
            new Vector3(lineWidth, lineHeight, halfL * 2f), boundaryMat);
        CreateCube(root, "Boundary Right", new Vector3(halfW, lineHeight * .5f, 0f),
            new Vector3(lineWidth, lineHeight, halfL * 2f), boundaryMat);

        if (createPerimeterWalls)
        {
            float wallHeight = 4f;
            float wallThickness = 0.35f;
            CreateCube(root, "Back Perimeter Wall", new Vector3(0f, wallHeight * .5f, floorLength * .5f + 1.2f),
                new Vector3(floorWidth + 2.4f, wallHeight, wallThickness), wallMat);
            CreateCube(root, "Left Perimeter Wall", new Vector3(-floorWidth * .5f - 1.2f, wallHeight * .5f, 0f),
                new Vector3(wallThickness, wallHeight, floorLength + 2.4f), wallMat);
            CreateCube(root, "Right Perimeter Wall", new Vector3(floorWidth * .5f + 1.2f, wallHeight * .5f, 0f),
                new Vector3(wallThickness, wallHeight, floorLength + 2.4f), wallMat);
        }

        CreateSpawn(root, "REIGN_Spawn", reignSpawn, Quaternion.Euler(0f, 90f, 0f), new Color(0.1f, 0.55f, 1f));
        CreateSpawn(root, "IRON_JAW_Spawn", ironJawSpawn, Quaternion.Euler(0f, -90f, 0f), new Color(1f, 0.25f, 0.12f));

        if (createLighting)
        {
            var lightObject = new GameObject("Combat Key Light");
            lightObject.transform.SetParent(root, false);
            lightObject.transform.position = new Vector3(0f, 8f, -2f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.color = new Color(1f, 0.91f, 0.80f);
            lightObject.transform.rotation = Quaternion.Euler(48f, -25f, 0f);

            var fillObject = new GameObject("Combat Fill Light");
            fillObject.transform.SetParent(root, false);
            fillObject.transform.position = new Vector3(0f, 5f, 3f);
            var fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.range = 18f;
            fill.intensity = 22f;
            fill.color = new Color(0.55f, 0.68f, 1f);
        }

        root.gameObject.isStatic = true;
    }

    private static void CreateSpawn(Transform parent, string name, Vector3 position, Quaternion rotation, Color color)
    {
        var marker = new GameObject(name);
        marker.transform.SetParent(parent, false);
        marker.transform.position = position + Vector3.up * 0.04f;
        marker.transform.rotation = rotation;
        var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = "Spawn Marker";
        visual.transform.SetParent(marker.transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.8f, 0.025f, 0.8f);
        var renderer = visual.GetComponent<Renderer>();
        renderer.sharedMaterial = MakeMaterial(name + "_Material", color);
        var collider = visual.GetComponent<Collider>();
        if (collider != null) DestroyImmediate(collider);
    }

    private static void CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader) { name = name };
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        else if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        return material;
    }
}
