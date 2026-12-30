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
        AnimatorControllerCheck:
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
