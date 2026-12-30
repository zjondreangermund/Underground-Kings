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
        combatCamera.distance = 5.8f;
        combatCamera.height = 2.35f;
        combatCamera.fieldOfView = 48f;
        combatCamera.allowMouseOrbit = true;
        combatCamera.allowKeyboardOrbit = true;

        Vector3 focus = fighter.transform.position + new Vector3(0f, 1.15f, 0f);
        cameraObject.transform.position = focus - fighter.transform.forward * 5.8f + Vector3.up * 2.35f;
        cameraObject.transform.rotation = Quaternion.LookRotation(focus - cameraObject.transform.position, Vector3.up);

        EditorSceneManager.MarkSceneDirty(fighter.scene);
        EditorSceneManager.MarkSceneDirty(cameraObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Selection.activeGameObject = cameraObject;
        Debug.Log("UNDERGROUND KINGS: Fighter test camera created. Hold right mouse and drag to orbit; scroll to zoom; Q/E also orbit.");
    }
}
#endif
