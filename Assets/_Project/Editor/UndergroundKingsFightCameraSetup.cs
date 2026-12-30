#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Creates a cinematic test camera around the currently placed fighter.</summary>
public static class UndergroundKingsFightCameraSetup
{
    [MenuItem("Underground Kings/Setup Fighter Test Camera")]
    private static void SetupFighterTestCamera()
    {
        GameObject fighter = GameObject.Find("IRON JAW");
        if (fighter == null) fighter = GameObject.Find("IRON_JAW");
        if (fighter == null)
        {
            EditorUtility.DisplayDialog("Underground Kings", "Could not find IRON JAW in the open scene. Make sure the fighter is placed in the Hierarchy.", "OK");
            return;
        }

        GameObject cameraObject = GameObject.Find("Main Camera");
        if (cameraObject == null) cameraObject = GameObject.Find("Fight Camera");
        if (cameraObject == null)
        {
            cameraObject = new GameObject("Fight Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
        }
        else
        {
            Camera existingCamera = cameraObject.GetComponent<Camera>();
            if (existingCamera == null) existingCamera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
        }

        UndergroundKingsCombatCamera combatCamera = cameraObject.GetComponent<UndergroundKingsCombatCamera>();
        if (combatCamera == null) combatCamera = cameraObject.AddComponent<UndergroundKingsCombatCamera>();
        combatCamera.fighterA = null;
        combatCamera.fighterB = fighter.transform;
        combatCamera.distance = 5.2f;
        combatCamera.height = 2.15f;
        combatCamera.focusOffset = new Vector3(0f, 1.25f, 0f);
        combatCamera.fieldOfView = 48f;
        combatCamera.allowOrbit = true;
        combatCamera.cameraSideDirection = new Vector3(0.38f, 0f, -1f);

        UndergroundKingsFighterTestControls controls = fighter.GetComponent<UndergroundKingsFighterTestControls>();
        if (controls == null) controls = fighter.AddComponent<UndergroundKingsFighterTestControls>();

        Vector3 focus = fighter.transform.position + new Vector3(0f, 1.25f, 0f);
        cameraObject.transform.position = focus - fighter.transform.forward * 5.2f + Vector3.up * 2.15f;
        cameraObject.transform.rotation = Quaternion.LookRotation(focus - cameraObject.transform.position, Vector3.up);

        EditorSceneManager.MarkSceneDirty(fighter.scene);
        EditorSceneManager.MarkSceneDirty(cameraObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Selection.activeGameObject = cameraObject;
        Debug.Log("UNDERGROUND KINGS: Fighter camera and animation controls ready. WASD move, Shift run, J/K/L/I punches, U elbow, O kick, B block, H hit reaction, Space dodge, R idle.");
    }
}
#endif
