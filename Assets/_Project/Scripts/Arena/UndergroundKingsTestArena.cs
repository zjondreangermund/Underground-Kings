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
    public bool createPerimeterWalls = false;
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

        // The imported warehouse stage supplies its own trusses, rails and signage.\n        // Avoid generating a second set of beams/walls that can obstruct the fight camera.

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


    private void CreateWarehouseDressing(Transform root, Material wallMat, Material accentMat)
    {
        Material steel = MakeMaterial("MAT_Industrial_Steel", new Color(.10f,.12f,.14f));
        Material pipeMat = MakeMaterial("MAT_Old_Pipes", new Color(.20f,.23f,.24f));
        Material red = MakeMaterial("MAT_Graffiti_Red", new Color(.85f,.08f,.06f));
        Material white = MakeMaterial("MAT_Graffiti_White", new Color(.88f,.86f,.78f));
        Material blue = MakeMaterial("MAT_Graffiti_Blue", new Color(.08f,.35f,.75f));
        float roofY = 6.2f;
        CreateCube(root,"Roof Beam Front",new Vector3(0,roofY,-floorLength*.5f),new Vector3(floorWidth+3,.22f,.28f),steel);
        CreateCube(root,"Roof Beam Back",new Vector3(0,roofY,floorLength*.5f),new Vector3(floorWidth+3,.22f,.28f),steel);
        CreateCube(root,"Roof Beam Left",new Vector3(-floorWidth*.5f,roofY,0),new Vector3(.28f,.22f,floorLength+2),steel);
        CreateCube(root,"Roof Beam Right",new Vector3(floorWidth*.5f,roofY,0),new Vector3(.28f,.22f,floorLength+2),steel);
        for(int i=-2;i<=2;i++)
        {
            float z=i*3.6f;
            CreateCube(root,"Overhead Truss "+i,new Vector3(0,roofY-.45f,z),new Vector3(floorWidth+2,.16f,.18f),steel);
            CreateCylinder(root,"Exposed Pipe "+i,new Vector3(0,roofY-1.05f,z+.6f),new Vector3(.10f,floorWidth+1,.10f),pipeMat,Quaternion.Euler(0,0,90));
        }
        CreateWallSign(root,"UNDERGROUND KINGS",new Vector3(0,3.1f,floorLength*.5f+1.025f),0,1.7f,white);
        CreateWallSign(root,"NO RULES",new Vector3(-floorWidth*.5f-1.025f,2.5f,1.5f),90,1.1f,red);
        CreateWallSign(root,"FIGHT NIGHT",new Vector3(floorWidth*.5f+1.025f,2.5f,-2),-90,1.0f,blue);
        CreateGraffiti(root,"Graffiti A",new Vector3(-floorWidth*.5f-.02f,2,-5.2f),90,red,white);
        CreateGraffiti(root,"Graffiti B",new Vector3(floorWidth*.5f+.02f,1.8f,5.4f),-90,blue,white);
        CreateGraffiti(root,"Graffiti C",new Vector3(-4.8f,2.15f,floorLength*.5f+.02f),0,red,blue);
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*(floorWidth*.5f-.25f);
            for(int j=-2;j<=2;j++)
            {
                float z=j*2.4f;
                CreateCube(root,"Crowd Barrier Rail",new Vector3(x,1,z),new Vector3(.12f,.12f,2.1f),steel);
                CreateCube(root,"Crowd Barrier Lower Rail",new Vector3(x,.48f,z),new Vector3(.10f,.10f,2.1f),steel);
                CreateCube(root,"Crowd Barrier Post",new Vector3(x,.75f,z-1.05f),new Vector3(.14f,1.5f,.14f),accentMat);
            }
        }
        for(int i=-1;i<=1;i++)
        {
            var fixture=new GameObject("Industrial Pendant "+i);
            fixture.transform.SetParent(root,false);
            fixture.transform.localPosition=new Vector3(i*4.5f,roofY-.7f,0);
            CreateCube(fixture.transform,"Lamp Housing",Vector3.zero,new Vector3(1.1f,.18f,.45f),steel);
            var light=fixture.AddComponent<Light>();
            light.type=LightType.Point; light.color=new Color(1f,.58f,.30f);
            light.intensity=8f; light.range=8f;
        }
    }

    private static void CreateGraffiti(Transform root,string name,Vector3 position,float yaw,Material primary,Material secondary)
    {
        var panel=new GameObject(name);
        panel.transform.SetParent(root,false);
        panel.transform.position=position;
        panel.transform.rotation=Quaternion.Euler(0,yaw,0);
        CreateWallSign(panel.transform,"KINGS",Vector3.zero,0,1.45f,primary);
        CreateWallSign(panel.transform,"OWN THE NIGHT",new Vector3(0,-.65f,-.01f),0,.28f,secondary);
        CreateCube(panel.transform,"Paint Slash 1",new Vector3(-1,.15f,-.015f),new Vector3(.12f,1.5f,.035f),secondary);
        CreateCube(panel.transform,"Paint Slash 2",new Vector3(1,.15f,-.015f),new Vector3(.12f,1.5f,.035f),primary);
    }

    private static void CreateWallSign(Transform parent,string label,Vector3 position,float yaw,float size,Material material)
    {
        var go=new GameObject(label.Replace(" ","_"));
        go.transform.SetParent(parent,false);
        go.transform.localPosition=position;
        go.transform.localRotation=Quaternion.Euler(0,yaw,0);
        var text=go.AddComponent<TextMesh>();
        text.text=label; text.anchor=TextAnchor.MiddleCenter; text.alignment=TextAlignment.Center;
        text.characterSize=0.06f; text.fontSize=48; text.fontStyle=FontStyle.Bold;
        text.color=material.HasProperty("_BaseColor")?material.GetColor("_BaseColor"):Color.white;
        go.transform.localScale=Vector3.one;
    }

    private static void CreateCylinder(Transform parent,string name,Vector3 position,Vector3 scale,Material material,Quaternion rotation)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name=name; go.transform.SetParent(parent,false);
        go.transform.localPosition=position; go.transform.localRotation=rotation; go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=material;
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
