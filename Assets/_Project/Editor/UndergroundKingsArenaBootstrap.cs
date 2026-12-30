#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// First-open project bootstrap. Creates the first test arena scene locally
/// when the project is pulled, without requiring the user to build it by hand.
/// Existing scenes are never overwritten.
/// </summary>
[InitializeOnLoad]
internal static class UndergroundKingsArenaBootstrap
{
    private const string ScenePath = "Assets/_Project/Scenes/Underground_Kings_Test_Arena.unity";

    static UndergroundKingsArenaBootstrap()
    {
        EditorApplication.delayCall += CreateSceneIfMissing;
    }

    [MenuItem("Underground Kings/Create or Open Test Arena")]
    private static void CreateOrOpen()
    {
        if (File.Exists(ScenePath))
        {
            Scene existing = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject builderObject = GameObject.Find("TestArenaBuilder");
            if (builderObject == null) builderObject = new GameObject("TestArenaBuilder");
            var arenaBuilder = builderObject.GetComponent<UndergroundKingsTestArena>();
            if (arenaBuilder == null) arenaBuilder = builderObject.AddComponent<UndergroundKingsTestArena>();
            arenaBuilder.BuildArena();
            if (builderObject.GetComponent<UndergroundKingsUI>() == null)
                builderObject.AddComponent<UndergroundKingsUI>();
            var lighting = builderObject.GetComponent<UndergroundKingsArenaLighting>();
            if (lighting == null) lighting = builderObject.AddComponent<UndergroundKingsArenaLighting>();
            lighting.BuildLighting();
            GameObject cameraObject = GameObject.Find("Arena Camera");
            if (cameraObject != null && cameraObject.GetComponent<UndergroundKingsCombatCamera>() == null)
                cameraObject.AddComponent<UndergroundKingsCombatCamera>();
            GameObject ironJaw = GameObject.Find("IRON JAW");
            if (ironJaw == null) ironJaw = GameObject.Find("IRON_JAW");
            if (ironJaw != null && ironJaw.GetComponent<UndergroundKingsFighterTestControls>() == null)
                ironJaw.AddComponent<UndergroundKingsFighterTestControls>();
            GameObject reign = GameObject.Find("REIGN");
            if (reign != null && reign.GetComponent<UndergroundKingsFighterTestControls>() == null)
                reign.AddComponent<UndergroundKingsFighterTestControls>();
            EditorSceneManager.MarkSceneDirty(existing);
            EditorSceneManager.SaveScene(existing);
            Selection.activeGameObject = builderObject;
            Debug.Log("UNDERGROUND KINGS: Front-end UI connected to the test scene.");
            return;
        }
        CreateSceneIfMissing();
    }

    private static void CreateSceneIfMissing()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (File.Exists(ScenePath)) return;

        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var arena = new GameObject("TestArenaBuilder");
        var builder = arena.AddComponent<UndergroundKingsTestArena>();
        builder.BuildArena();
        arena.AddComponent<UndergroundKingsUI>();
        arena.AddComponent<UndergroundKingsArenaLighting>().BuildLighting();

        var cameraObject = new GameObject("Arena Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 8.5f, -13f);
        cameraObject.transform.rotation = Quaternion.Euler(24f, 0f, 0f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 48f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 150f;
        cameraObject.AddComponent<UndergroundKingsCombatCamera>();

        scene.name = "Underground_Kings_Test_Arena";
        EditorSceneManager.SaveScene(scene, ScenePath);

        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool alreadyListed = scenes.Exists(s => s.path == ScenePath);
        if (!alreadyListed)
        {
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        Selection.activeGameObject = arena;
        Debug.Log("UNDERGROUND KINGS: First test arena created at " + ScenePath);
    }
}
#endif
