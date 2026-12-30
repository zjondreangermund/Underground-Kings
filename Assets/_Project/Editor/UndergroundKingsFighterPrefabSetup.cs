#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class UndergroundKingsFighterPrefabSetup
{
    private const string Root = "Assets/_Project/Art/Characters/Iron_Jaw";
    private const string PrefabFolder = Root + "/Prefabs";
    private const string PrefabPath = PrefabFolder + "/IRON_JAW_Fighter.prefab";
    private const string ControllerPath = PrefabFolder + "/IRON_JAW.controller";

    [MenuItem("Underground Kings/Characters/Create IRON JAW Fighter Prefab")]
    private static void CreateFighterPrefab()
    {
        string riggedPath = FindModel(Root + "/Rigged", "character_mixamo");
        if (string.IsNullOrEmpty(riggedPath))
        {
            EditorUtility.DisplayDialog("IRON JAW", "Rigged character FBX not found. Check the Rigged folder.", "OK");
            return;
        }

        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(riggedPath);
        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        if (model == null || controller == null)
        {
            EditorUtility.DisplayDialog("IRON JAW", "The character model or Animator Controller could not be loaded. Confirm the controller exists in Iron_Jaw/Prefabs.", "OK");
            return;
        }

        Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(riggedPath)
            .OfType<Avatar>().FirstOrDefault(a => a != null && a.isHuman);
        if (avatar == null)
        {
            EditorUtility.DisplayDialog("IRON JAW", "No valid Humanoid Avatar was found on the rigged character FBX.", "OK");
            return;
        }

        if (!AssetDatabase.IsValidFolder(PrefabFolder))
            AssetDatabase.CreateFolder(Root, "Prefabs");

        GameObject instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (instance == null) instance = UnityEngine.Object.Instantiate(model);
        instance.name = "IRON JAW";
        instance.transform.position = Vector3.zero;
        instance.transform.rotation = Quaternion.identity;

        Animator animator = instance.GetComponent<Animator>();
        if (animator == null) animator = instance.AddComponent<Animator>();
        animator.avatar = avatar;
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = true;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);

        if (saved == null)
        {
            EditorUtility.DisplayDialog("IRON JAW", "Unity could not save the fighter prefab. Check the Console for errors.", "OK");
            return;
        }

        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(saved);
        Selection.activeObject = saved;
        EditorUtility.DisplayDialog("IRON JAW prefab ready",
            "Created " + PrefabPath + ". The character, Humanoid Avatar and Animator Controller are connected. Next, drag the prefab into the arena or use the placement command.", "OK");
    }

    [MenuItem("Underground Kings/Characters/Place IRON JAW In Test Arena")]
    private static void PlaceFighter()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("IRON JAW", "Create the IRON JAW Fighter Prefab first.", "OK");
            return;
        }

        if (SceneManager.GetActiveScene().name != "Underground_Kings_Test_Arena")
        {
            string scenePath = "Assets/_Project/Scenes/Underground_Kings_Test_Arena.unity";
            if (!System.IO.File.Exists(scenePath))
            {
                EditorUtility.DisplayDialog("IRON JAW", "Test Arena scene not found. Open or create the test arena first.", "OK");
                return;
            }
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }

        GameObject old = GameObject.Find("IRON JAW");
        if (old != null) UnityEngine.Object.DestroyImmediate(old);

        GameObject fighter = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        if (fighter == null) fighter = UnityEngine.Object.Instantiate(prefab);
        fighter.name = "IRON JAW";
        fighter.transform.position = new Vector3(-2.0f, 0.15f, 0f);
        fighter.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        Undo.RegisterCreatedObjectUndo(fighter, "Place IRON JAW in arena");
        Selection.activeGameObject = fighter;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("UNDERGROUND KINGS: IRON JAW fighter prefab placed in the test arena.");
    }


    [MenuItem("Underground Kings/Characters/Place IRON JAW On Meshy Warehouse Stage")]
    private static void PlaceFighterOnMeshyStage()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("IRON JAW", "Create the IRON JAW Fighter Prefab first.", "OK");
            return;
        }

        // Use the currently open scene; do not open or regenerate the procedural arena.
        GameObject stage = SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Select(t => t.gameObject)
            .FirstOrDefault(go => go.name.IndexOf("Meshy_AI_Warehouse_Fighting_Arena_Stage", StringComparison.OrdinalIgnoreCase) >= 0);

        if (stage == null)
        {
            EditorUtility.DisplayDialog("IRON JAW", "I can't find the imported Meshy warehouse stage in the current scene. Keep that stage in the Hierarchy, then run this command again.", "OK");
            return;
        }

        // Meshy exported this stage at a very small source scale. Target an approximately
        // 8 metre longest deck dimension from its current measured renderer bounds.
        Renderer[] beforeScale = stage.GetComponentsInChildren<Renderer>(true);
        if (beforeScale.Length == 0)
        {
            EditorUtility.DisplayDialog("IRON JAW", "The Meshy stage has no visible renderers.", "OK");
            return;
        }

        Bounds currentBounds = beforeScale[0].bounds;
        for (int i = 1; i < beforeScale.Length; i++) currentBounds.Encapsulate(beforeScale[i].bounds);
        float currentFootprint = Mathf.Max(currentBounds.size.x, currentBounds.size.z);
        if (currentFootprint < 0.001f)
        {
            EditorUtility.DisplayDialog("IRON JAW", "The Meshy stage mesh has an invalid or empty footprint.", "OK");
            return;
        }

        float scaleMultiplier = 8f / currentFootprint;
        stage.transform.localScale = stage.transform.localScale * scaleMultiplier;
        Physics.SyncTransforms();

        Renderer[] renderers = stage.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            EditorUtility.DisplayDialog("IRON JAW", "The Meshy stage has no visible renderers, so I can't calculate its floor position.", "OK");
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);

        // Prefer the broad, thin renderer that represents the fighting deck.
        // The full-stage bounds include the overhead truss, which must never be used as the floor height.
        Renderer floorRenderer = renderers
            .Where(r => r.enabled && r.bounds.size.x > 2f && r.bounds.size.z > 2f && r.bounds.size.y < 1.5f)
            .OrderByDescending(r => r.bounds.size.x * r.bounds.size.z)
            .FirstOrDefault();

        Bounds floorBounds = floorRenderer != null ? floorRenderer.bounds : bounds;
        float floorY = floorRenderer != null ? floorBounds.max.y : bounds.min.y + 0.15f;
        Vector3 floorPosition = new Vector3(floorBounds.center.x - floorBounds.size.x * 0.22f, floorY + 0.04f, floorBounds.center.z);

        GameObject old = SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Select(t => t.gameObject)
            .FirstOrDefault(go => go.name == "IRON JAW");
        if (old != null) Undo.DestroyObjectImmediate(old);

        GameObject fighter = PrefabUtility.InstantiatePrefab(prefab, SceneManager.GetActiveScene()) as GameObject;
        if (fighter == null) fighter = UnityEngine.Object.Instantiate(prefab);
        fighter.name = "IRON JAW";
        fighter.transform.position = floorPosition;
        fighter.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        Undo.RegisterCreatedObjectUndo(fighter, "Place IRON JAW on Meshy warehouse stage");
        Selection.activeGameObject = fighter;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("UNDERGROUND KINGS: Meshy stage deck targeted to an 8m longest footprint; IRON JAW placed on the left side at " + floorPosition + ". Stage bounds: " + bounds.size + ".");
    }

    private static string FindModel(string folder, string token)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return null;
        return AssetDatabase.FindAssets("t:Model", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) &&
                                 p.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
            ?? AssetDatabase.FindAssets("t:Model", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase));
    }
}
#endif
