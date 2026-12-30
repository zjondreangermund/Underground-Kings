#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Builds a clean, clip-driven Animator Controller from the user's locally imported
/// Humanoid FBX animation clips. Source FBXs stay local; only this editor script is shared.
/// </summary>
public static class UndergroundKingsAnimationWorkbench
{
    private const string Root = "Assets/_Project/Art/Characters";
    private sealed class Slot { public string state; public string[] terms; public bool loop; public float speed; }

    private static readonly Slot[] Slots =
    {
        new Slot { state="Combat_Idle", terms=new[]{"combat idle","fighting idle","guard idle","idle turn","idle"}, loop=true, speed=1f },
        new Slot { state="Walk", terms=new[]{"walk","walking","combat walk","forward walk"}, loop=true, speed=1f },
        new Slot { state="Run", terms=new[]{"run","running","sprint"}, loop=true, speed=1.05f },
        new Slot { state="Jab", terms=new[]{"left jab","jab","quick punch"}, loop=false, speed=1f },
        new Slot { state="Hook", terms=new[]{"short hook","left hook","hook"}, loop=false, speed=1f },
        new Slot { state="Uppercut", terms=new[]{"uppercut","right uppercut"}, loop=false, speed=1f },
        new Slot { state="Combo", terms=new[]{"punch combo","boxing combo","combo"}, loop=false, speed=1f },
        new Slot { state="Elbow", terms=new[]{"elbow strike","elbow"}, loop=false, speed=1f },
        new Slot { state="Kick", terms=new[]{"kick","front kick","spartan kick"}, loop=false, speed=1f },
        new Slot { state="Block", terms=new[]{"block1","block","guard"}, loop=true, speed=1f },
        new Slot { state="HitReaction", terms=new[]{"hit reaction","hit react","getting hit"}, loop=false, speed=1f },
        new Slot { state="Dodge", terms=new[]{"stand dodge","dodge","evade"}, loop=false, speed=1f }
    };

    [MenuItem("Underground Kings/Animation Workbench/Build IRON JAW Controller")]
    private static void BuildIronJaw() { Build("Iron_Jaw", "IRON_JAW"); }

    [MenuItem("Underground Kings/Animation Workbench/Build REIGN Controller")]
    private static void BuildReign() { Build("Reign", "REIGN"); }

    [MenuItem("Underground Kings/Animation Workbench/Build Controller For Selected Fighter")]
    private static void BuildSelected()
    {
        var go = Selection.activeGameObject;
        if (go == null) { EditorUtility.DisplayDialog("Animation Workbench","Select a fighter in the Hierarchy first.","OK"); return; }
        string n = go.name.ToLowerInvariant();
        if (n.Contains("iron")) Build("Iron_Jaw","IRON_JAW");
        else if (n.Contains("reign")) Build("Reign","REIGN");
        else EditorUtility.DisplayDialog("Animation Workbench","Select IRON JAW or REIGN.","OK");
    }

    private static void Build(string folder, string fighterName)
    {
        string source = Root + "/" + folder;
        string animationFolder = source + "/Animations";

        // Only scan the dedicated animation FBX folder. Scanning the whole
        // character folder also picked up clips embedded in the rigged model FBX,
        // silently selecting the older Mixamo clips instead of the new exports.
        if (!AssetDatabase.IsValidFolder(animationFolder))
        {
            EditorUtility.DisplayDialog("Animation Workbench",
                "Animation folder not found: " + animationFolder +
                "\n\nPut the NEW animation FBX files in this folder, then rebuild the controller.", "OK");
            return;
        }

        var assetPaths = AssetDatabase.FindAssets("t:AnimationClip", new[]{animationFolder})
            .Concat(AssetDatabase.FindAssets("t:Model", new[]{animationFolder}))
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .Where(assetPath => assetPath.StartsWith(animationFolder + "/", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var clipSources = new List<KeyValuePair<AnimationClip,string>>();
        foreach (string assetPath in assetPaths)
        {
            foreach (var clip in AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<AnimationClip>())
            {
                if (clip == null || clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase)) continue;
                clipSources.Add(new KeyValuePair<AnimationClip,string>(clip, assetPath));
            }
        }
        var clips = clipSources
            .GroupBy(pair => pair.Key.name)
            .Select(group => group.First().Key)
            .ToList();

        if (clips.Count == 0)
        {
            EditorUtility.DisplayDialog("Animation Workbench",
                "No AnimationClip assets were found under " + source + ". Import the character's animation FBXs into its Animations folder, then try again.","OK");
            return;
        }

        string controllerFolder = source + "/Controllers";
        if (!AssetDatabase.IsValidFolder(controllerFolder))
        {
            if (!AssetDatabase.IsValidFolder(source)) AssetDatabase.CreateFolder(Root, folder);
            AssetDatabase.CreateFolder(source, "Controllers");
        }
        string controllerPath = controllerFolder + "/" + fighterName + "_Combat.controller";
        // Rebuild from the currently imported FBX clips every time. This prevents
        // stale controller assets from surviving a re-import or clip-selection fix.
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
            AssetDatabase.DeleteAsset(controllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var machine = controller.layers[0].stateMachine;

        var found = new Dictionary<string, AnimationClip>();
        foreach (var slot in Slots)
        {
            AnimationClip clip = FindBest(clips, slot.terms);
            if (clip == null) continue;
            var state = machine.AddState(slot.state);
            state.motion = clip;
            state.speed = slot.speed;
            state.writeDefaultValues = true;
            found[slot.state] = clip;
        }

        if (!found.ContainsKey("Combat_Idle"))
        {
            EditorUtility.DisplayDialog("Animation Workbench",
                "No combat idle or idle clip was found. Controller was not assigned. Available clips: " +
                string.Join(", ", clips.Select(c=>c.name).Take(18)), "OK");
            AssetDatabase.DeleteAsset(controllerPath);
            return;
        }
        machine.defaultState = machine.states.First(s => s.state.name == "Combat_Idle").state;

        GameObject fighter = FindFighter(fighterName);
        if (fighter != null)
        {
            Animator animator = fighter.GetComponentInChildren<Animator>(true);
            if (animator != null) animator.runtimeAnimatorController = controller;
            var controls = fighter.GetComponent<UndergroundKingsFighterTestControls>();
            if (controls == null) controls = Undo.AddComponent<UndergroundKingsFighterTestControls>(fighter);
            var so = new SerializedObject(controls);
            Assign(so,"idleState","Combat_Idle");
            Assign(so,"walkState",found.ContainsKey("Walk")?"Walk":"");
            Assign(so,"runState",found.ContainsKey("Run")?"Run":"");
            Assign(so,"jabState",found.ContainsKey("Jab")?"Jab":"");
            Assign(so,"hookState",found.ContainsKey("Hook")?"Hook":"");
            Assign(so,"uppercutState",found.ContainsKey("Uppercut")?"Uppercut":"");
            Assign(so,"comboState",found.ContainsKey("Combo")?"Combo":"");
            Assign(so,"elbowState",found.ContainsKey("Elbow")?"Elbow":"");
            Assign(so,"kickState",found.ContainsKey("Kick")?"Kick":"");
            Assign(so,"blockState",found.ContainsKey("Block")?"Block":"");
            Assign(so,"hitState",found.ContainsKey("HitReaction")?"HitReaction":"");
            Assign(so,"dodgeState",found.ContainsKey("Dodge")?"Dodge":"");
            // Give each fighter a distinct movement rhythm even while sharing the
            // same core move categories. Fine-tune after testing the actual clips.
            SetFloat(so,"moveSpeed", fighterName=="REIGN" ? 3.0f : 2.35f);
            SetFloat(so,"runSpeed", fighterName=="REIGN" ? 4.8f : 3.75f);
            SetFloat(so,"turnSpeed", fighterName=="REIGN" ? 600f : 420f);
            SetFloat(so,"crossFade", fighterName=="REIGN" ? 0.10f : 0.17f);
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(animator);
            EditorUtility.SetDirty(controls);
            EditorSceneManagerSave(fighter);
        }

        AssetDatabase.SaveAssets();
        Selection.activeObject = controller;
        string summary = string.Join("\n", found.Select(kv =>
        {
            var sourcePair = clipSources.First(pair => pair.Key == kv.Value);
            return kv.Key + "  ←  " + kv.Value.name + "\n    from: " + sourcePair.Value;
        }));
        string available = string.Join("\n", clips.Select(clip =>
        {
            var sourcePair = clipSources.First(pair => pair.Key == clip);
            return clip.name + "  [" + sourcePair.Value + "]";
        }).Take(40));
        EditorUtility.DisplayDialog("Animation Controller Built",
            fighterName + " controller created with " + found.Count + " mapped states.\n\nMAPPED:\n" + summary +
            "\n\nCLIPS FOUND (" + clips.Count + "):\n" + available +
            (fighter == null ? "\n\nNo matching fighter object was found in the open scene; assign the controller manually." : ""),
            "Great");
        Debug.Log("UNDERGROUND KINGS: " + fighterName + " combat controller built. Found " + clips.Count +
            " clips; mapped " + found.Count + " states.\nMAPPED:\n" + summary + "\nALL CLIPS:\n" + available);
    }

    private static AnimationClip FindBest(List<AnimationClip> clips, string[] terms)
    {
        // Prefer the most descriptive combat-specific phrase. The previous scoring
        // allowed a generic exact "Idle" clip to beat a better "Combat Idle" match,
        // which made the new controller look like it was still using old animations.
        AnimationClip best = null;
        int bestScore = 0;
        foreach (var clip in clips)
        {
            string name = Normalize(clip.name);
            int score = 0;
            for (int i = 0; i < terms.Length; i++)
            {
                string term = Normalize(terms[i]);
                int specificity = term.Length * 10;
                int priority = (terms.Length - i) * 3;
                int candidate = 0;

                if (name == term) candidate = 1000 + specificity + priority;
                else if (name.Contains(term)) candidate = 500 + specificity + priority;
                else if (term.Contains(name) && name.Length >= 5)
                    candidate = 200 + name.Length * 10 + priority;

                if (candidate > score) score = candidate;
            }

            // Reject very broad, weak partial matches (for example "Idle" matching
            // a clip with an unrelated compound name).
            if (score > bestScore)
            {
                best = clip;
                bestScore = score;
            }
        }
        return bestScore >= 250 ? best : null;
    }

    private static string Normalize(string s)
    {
        return new string(s.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
    }

    private static GameObject FindFighter(string name)
    {
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            if (go.scene.IsValid() && (go.name.Equals(name,StringComparison.OrdinalIgnoreCase) ||
                (name=="IRON_JAW" && go.name.Equals("IRON JAW",StringComparison.OrdinalIgnoreCase))))
                return go;
        return null;
    }

    private static void Assign(SerializedObject so,string field,string value)
    {
        var p=so.FindProperty(field); if(p!=null) p.stringValue=value;
    }

    private static void SetFloat(SerializedObject so,string field,float value)
    {
        var p=so.FindProperty(field); if(p!=null) p.floatValue=value;
    }

    private static void EditorSceneManagerSave(GameObject go)
    {
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(go.scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
    }
}
#endif
