using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace UndergroundKings.EditorTools
{
    /// <summary>
    /// Builds the first modular warehouse blockout using Unity primitives.
    /// Run from the Unity menu: Underground Kings > Build Warehouse Arena.
    /// All generated objects remain editable in the scene hierarchy.
    /// </summary>
    public static class WarehouseArenaBuilder
    {
        private const string Root = "Assets/_Project";
        private const string MaterialFolder = Root + "/Art/Materials/Warehouse";
        private const string SceneFolder = Root + "/Scenes";
        private const string ScenePath = SceneFolder + "/Warehouse_Arena.unity";

        [MenuItem("Underground Kings/Build Warehouse Arena")]
        public static void Build()
        {
            EnsureFolder("Assets/_Project/Art");
            EnsureFolder("Assets/_Project/Art/Materials");
            EnsureFolder(MaterialFolder);
            EnsureFolder(SceneFolder);

            var concrete = Material("M_Warehouse_Concrete", new Color(0.24f, 0.25f, 0.25f));
            var darkMetal = Material("M_Warehouse_DarkMetal", new Color(0.075f, 0.085f, 0.09f));
            var brick = Material("M_Warehouse_AgedBrick", new Color(0.25f, 0.16f, 0.13f));
            var yellow = Material("M_Warehouse_SafetyYellow", new Color(0.88f, 0.55f, 0.08f));
            var wood = Material("M_Warehouse_Wood", new Color(0.25f, 0.16f, 0.09f));
            var barrel = Material("M_Warehouse_Barrel", new Color(0.12f, 0.20f, 0.22f));
            var black = Material("M_Warehouse_Black", new Color(0.025f, 0.03f, 0.035f));

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var sceneRoot = new GameObject("UNDERGROUND KINGS - WAREHOUSE ARENA 01");

            // Main shell: 32m x 24m footprint, 9m clear height.
            Box("Concrete Floor", new Vector3(0f, -0.25f, 0f), new Vector3(32f, 0.5f, 24f), concrete, sceneRoot.transform);
            Box("Back Wall", new Vector3(0f, 4.5f, 12f), new Vector3(32f, 9f, 0.5f), brick, sceneRoot.transform);
            Box("Left Wall", new Vector3(-16f, 4.5f, 0f), new Vector3(0.5f, 9f, 24f), brick, sceneRoot.transform);
            Box("Right Wall", new Vector3(16f, 4.5f, 0f), new Vector3(0.5f, 9f, 24f), brick, sceneRoot.transform);
            // Front wall is split to leave a wide fighter entrance.
            Box("Front Wall Left", new Vector3(-11f, 4.5f, -12f), new Vector3(10f, 9f, 0.5f), brick, sceneRoot.transform);
            Box("Front Wall Right", new Vector3(11f, 4.5f, -12f), new Vector3(10f, 9f, 0.5f), brick, sceneRoot.transform);
            Box("Entrance Header", new Vector3(0f, 8.1f, -12f), new Vector3(12f, 1.8f, 0.5f), darkMetal, sceneRoot.transform);

            // Steel columns and roof trusses.
            float[] xs = { -12f, -4f, 4f, 12f };
            float[] zs = { -8f, 0f, 8f };
            foreach (float x in xs)
            foreach (float z in zs)
            {
                Box("Steel Support Column", new Vector3(x, 4.5f, z), new Vector3(0.55f, 9f, 0.55f), darkMetal, sceneRoot.transform);
                Box("Column Safety Foot", new Vector3(x, 0.25f, z), new Vector3(0.9f, 0.5f, 0.9f), yellow, sceneRoot.transform);
            }

            for (int i = 0; i < 5; i++)
            {
                float z = -10f + i * 5f;
                Box("Roof Cross Beam", new Vector3(0f, 8.55f, z), new Vector3(32f, 0.35f, 0.45f), darkMetal, sceneRoot.transform);
            }
            Box("Left Roof Girder", new Vector3(-8f, 8.25f, 0f), new Vector3(0.4f, 0.4f, 23f), darkMetal, sceneRoot.transform);
            Box("Right Roof Girder", new Vector3(8f, 8.25f, 0f), new Vector3(0.4f, 0.4f, 23f), darkMetal, sceneRoot.transform);

            // Open central fighting floor and painted boundary.
            Box("Fight Boundary Front", new Vector3(0f, 0.015f, -5.4f), new Vector3(14f, 0.035f, 0.12f), yellow, sceneRoot.transform);
            Box("Fight Boundary Back", new Vector3(0f, 0.015f, 5.4f), new Vector3(14f, 0.035f, 0.12f), yellow, sceneRoot.transform);
            Box("Fight Boundary Left", new Vector3(-7f, 0.015f, 0f), new Vector3(0.12f, 0.035f, 10.8f), yellow, sceneRoot.transform);
            Box("Fight Boundary Right", new Vector3(7f, 0.015f, 0f), new Vector3(0.12f, 0.035f, 10.8f), yellow, sceneRoot.transform);

            // Crowd-control barriers around the floor, with openings at the corners.
            for (int i = 0; i < 5; i++)
            {
                float x = -6f + i * 3f;
                if (i == 2) continue;
                Box("Crowd Barrier Front", new Vector3(x, 0.65f, -6.5f), new Vector3(2.7f, 1.3f, 0.16f), darkMetal, sceneRoot.transform);
                Box("Crowd Barrier Back", new Vector3(x, 0.65f, 6.5f), new Vector3(2.7f, 1.3f, 0.16f), darkMetal, sceneRoot.transform);
            }
            for (int i = 0; i < 3; i++)
            {
                float z = -3f + i * 3f;
                Box("Crowd Barrier Left", new Vector3(-7.8f, 0.65f, z), new Vector3(0.16f, 1.3f, 2.7f), darkMetal, sceneRoot.transform);
                Box("Crowd Barrier Right", new Vector3(7.8f, 0.65f, z), new Vector3(0.16f, 1.3f, 2.7f), darkMetal, sceneRoot.transform);
            }

            // Modular environmental props outside the main fighting space.
            PropCrate("Crate Stack A", new Vector3(-12.5f, 0.8f, -3.5f), wood, sceneRoot.transform);
            PropCrate("Crate Stack B", new Vector3(-12.5f, 0.8f, -6.0f), wood, sceneRoot.transform);
            PropCrate("Crate Stack C", new Vector3(-12.5f, 2.4f, -6.0f), wood, sceneRoot.transform);
            Barrel(new Vector3(12.5f, 0.65f, -4f), barrel, sceneRoot.transform);
            Barrel(new Vector3(12.5f, 0.65f, -6f), barrel, sceneRoot.transform);
            Box("Backstage Table", new Vector3(-11.5f, 0.85f, 7.8f), new Vector3(3.2f, 0.18f, 1.2f), wood, sceneRoot.transform);
            Box("Backstage Table Legs", new Vector3(-12.7f, 0.4f, 7.8f), new Vector3(0.15f, 0.8f, 0.15f), darkMetal, sceneRoot.transform);
            Box("Backstage Table Legs", new Vector3(-10.3f, 0.4f, 7.8f), new Vector3(0.15f, 0.8f, 0.15f), darkMetal, sceneRoot.transform);

            // Fighter entrance tunnel and two spawn points facing the centre.
            Box("Entrance Tunnel Floor", new Vector3(0f, 0.02f, -10f), new Vector3(7f, 0.08f, 4f), black, sceneRoot.transform);
            Box("Entrance Tunnel Left", new Vector3(-3.6f, 2.2f, -10f), new Vector3(0.25f, 4.4f, 4f), darkMetal, sceneRoot.transform);
            Box("Entrance Tunnel Right", new Vector3(3.6f, 2.2f, -10f), new Vector3(0.25f, 4.4f, 4f), darkMetal, sceneRoot.transform);
            Spawn("Spawn_REIGN", new Vector3(-3.2f, 0.1f, -1.8f), 25f, sceneRoot.transform);
            Spawn("Spawn_IRON_JAW", new Vector3(3.2f, 0.1f, 1.8f), 205f, sceneRoot.transform);

            // Industrial fixtures and moody warm/cool lighting.
            for (int i = 0; i < 4; i++)
            {
                float x = -9f + i * 6f;
                LightFixture("Hanging Industrial Light", new Vector3(x, 7.7f, 0f), yellow, sceneRoot.transform);
            }
            Spot("Fight Floor Key Light", new Vector3(0f, 7.8f, 0f), new Vector3(90f, 0f, 0f), 1100f, 68f, new Color(1f, 0.78f, 0.56f), sceneRoot.transform);
            Spot("Entrance Backlight", new Vector3(0f, 6.5f, -8.5f), new Vector3(65f, 0f, 0f), 850f, 55f, new Color(0.35f, 0.52f, 1f), sceneRoot.transform);
            Spot("Backstage Warm Light", new Vector3(-11f, 6.5f, 8f), new Vector3(90f, 0f, 0f), 650f, 55f, new Color(1f, 0.55f, 0.28f), sceneRoot.transform);

            var cameraObject = new GameObject("Warehouse Overview Camera");
            cameraObject.transform.SetParent(sceneRoot.transform);
            cameraObject.transform.position = new Vector3(0f, 14f, -21f);
            cameraObject.transform.rotation = Quaternion.Euler(27f, 0f, 0f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 58f;
            camera.farClipPlane = 150f;
            camera.tag = "MainCamera";

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.16f, 0.17f, 0.19f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.075f, 0.08f, 0.09f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.018f;

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = sceneRoot;
            Debug.Log("Warehouse Arena 01 blockout created at " + ScenePath);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static Material Material(string name, Color color)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject Box(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private static void PropCrate(string name, Vector3 position, Material material, Transform parent)
        {
            Box(name, position, new Vector3(1.5f, 1.5f, 1.5f), material, parent);
            Box(name + " - Reinforcement", position + new Vector3(0f, 0f, -0.77f), new Vector3(1.52f, 0.12f, 0.08f), Material("M_Warehouse_DarkMetal", new Color(0.075f, 0.085f, 0.09f)), parent);
        }

        private static void Barrel(Vector3 position, Material material, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Steel Barrel";
            go.transform.SetParent(parent);
            go.transform.position = position;
            go.transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);
            go.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void Spawn(string name, Vector3 position, float yaw, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private static void LightFixture(string name, Vector3 position, Material material, Transform parent)
        {
            Box(name + " Housing", position, new Vector3(2.2f, 0.18f, 0.55f), material, parent);
            var lightObject = new GameObject(name + " Point Light");
            lightObject.transform.SetParent(parent);
            lightObject.transform.position = position + Vector3.down * 0.25f;
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 8f;
            light.intensity = 3.2f;
            light.color = new Color(1f, 0.78f, 0.58f);
        }

        private static void Spot(string name, Vector3 position, Vector3 euler, float intensity, float angle, Color color, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(euler);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.intensity = intensity;
            light.range = 24f;
            light.spotAngle = angle;
            light.color = color;
            light.shadows = LightShadows.Soft;
        }
    }
}
