#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Builds IRON JAW's Animator Controller from the locally imported Meshy FBX clips.
/// The FBX files stay local; this editor utility discovers them in the project.
/// </summary>
internal static class UndergroundKingsIronJawSetup
{
    private const string CharacterRoot = "Assets/_Project/Art/Characters/Iron_Jaw";
    private const string ControllerFolder = "Assets/_Project/Art/Characters/Iron_Jaw/Prefabs";
    private const string ControllerPath = ControllerFolder + "/IRON_JAW.controller";

    [MenuItem("Underground Kings/Characters/Build IRON JAW Animator")]
    private static void BuildAnimator()
    {
        string animationFbx = FindFbxContaining(CharacterRoot + "/Animations", "animated_mixamo");
        if (string.IsNullOrEmpty(animationFbx))
        {
            EditorUtility.DisplayDialog("IRON JAW setup",
                "I couldn't find the animation FBX. Check that the Meshy animated FBX is inside " +
                CharacterRoot + "/Animations, then run this command again.", "OK");
            return;
        }

        string characterFbx = FindFbxContaining(CharacterRoot + "/Rigged", "character_mixamo");
        if (string.IsNullOrEmpty(characterFbx))
            characterFbx = FindAnyFbx(CharacterRoot + "/Rigged");

        if (string.IsNullOrEmpty(characterFbx))
        {
            EditorUtility.DisplayDialog("IRON JAW setup",
                "I couldn't find the rigged character FBX in " + CharacterRoot + "/Rigged.", "OK");
            return;
        }

        var clips = AssetDatabase.LoadAllAssetsAtPath(animationFbx)
            .OfType<AnimationClip>()
            .Where(c => c != null && !c.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
            .GroupBy(c => c.name)
            .Select(g => g.First())
            .ToList();

        if (clips.Count == 0)
        {
            EditorUtility.DisplayDialog("IRON JAW setup", "No animation clips were found inside the animation FBX.", "OK");
            return;
        }

        if (!AssetDatabase.IsValidFolder(ControllerFolder))
            AssetDatabase.CreateFolder(CharacterRoot, "Prefabs");

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        else
        {
            foreach (var layer in controller.layers)
            {
                var sm = layer.stateMachine;
                foreach (var state in sm.states) sm.RemoveState(state.state);
                foreach (var child in sm.anyStateTransitions) sm.RemoveAnyStateTransition(child);
                foreach (var child in sm.entryTransitions) sm.RemoveEntryTransition(child);
            }
        }

        controller.parameters = new[]
        {
            new AnimatorControllerParameter { name = "MoveSpeed", type = AnimatorControllerParameterType.Float },
            new AnimatorControllerParameter { name = "Guard", type = AnimatorControllerParameterType.Bool },
            new AnimatorControllerParameter { name = "Attack", type = AnimatorControllerParameterType.Trigger },
            new AnimatorControllerParameter { name = "Block", type = AnimatorControllerParameterType.Trigger },
            new AnimatorControllerParameter { name = "Hit", type = AnimatorControllerParameterType.Trigger },
            new AnimatorControllerParameter { name = "Dodge", type = AnimatorControllerParameterType.Trigger }
        };

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        machine.name = "IRON JAW Combat";
        var states = new Dictionary<string, AnimatorState>(StringComparer.OrdinalIgnoreCase);
        foreach (AnimationClip clip in clips)
        {
            AnimatorState state = machine.AddState(clip.name);
            state.motion = clip;
            state.writeDefaultValues = true;
            states[clip.name] = state;
        }

        AnimatorState idle = FindState(states, "Combat_Idle_Turn_Left")
            ?? FindState(states, "Boxing_Guard_Prep_Straight_Punch")
            ?? states.Values.First();

        machine.defaultState = idle;

        // Keep one-shot attacks/reactions available as named states. Gameplay code
        // can trigger these through parameters once the combat state driver is added.
        AddTriggerTransition(machine, idle, states, "Left_Jab_from_Guard", "Attack");
        AddTriggerTransition(machine, idle, states, "Right_Jab_from_Guard", "Attack");
        AddTriggerTransition(machine, idle, states, "Left_Short_Hook_from_Guard", "Attack");
        AddTriggerTransition(machine, idle, states, "Right_Upper_Hook_from_Guard", "Attack");
        AddTriggerTransition(machine, idle, states, "Right_Uppercut_from_Guard", "Attack");
        AddTriggerTransition(machine, idle, states, "Elbow_Strike", "Attack");
        AddTriggerTransition(machine, idle, states, "Punch_Combo", "Attack");
        AddTriggerTransition(machine, idle, states, "Hit_Reaction", "Hit");
        AddTriggerTransition(machine, idle, states, "Hit_Reaction_1", "Hit");
        AddTriggerTransition(machine, idle, states, "Block1", "Block");
        AddTriggerTransition(machine, idle, states, "Stand_Dodge_1", "Dodge");

        foreach (var pair in states)
        {
            if (pair.Value == idle) continue;
            if (pair.Key.StartsWith("Running", StringComparison.OrdinalIgnoreCase) ||
                pair.Key.StartsWith("Walking", StringComparison.OrdinalIgnoreCase))
                continue;

            AnimatorStateTransition back = pair.Value.Add exitTransition();
        }

        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(controller);
        Selection.activeObject = controller;
        EditorUtility.DisplayDialog("IRON JAW Animator created",
            "Created " + ControllerPath + " with " + clips.Count +
            " imported clips. The default state is " + idle.name +
            ". Next, assign this controller to IRON JAW's Animator component.", "OK");
    }

    private static void AddTriggerTransition(AnimatorStateMachine machine, AnimatorState idle,
        Dictionary<string, AnimatorState> states, string clipName, string parameter)
    {
        AnimatorState target = FindState(states, clipName);
        if (target == null || target == idle) return;
        AnimatorStateTransition transition = machine.AddAnyStateTransition(target);
        transition.hasExitTime = false;
        transition.duration = 0.08f;
        transition.AddCondition(AnimatorConditionMode.If, 0f, parameter);
        AnimatorStateTransition back = target.AddTransition(idle);
        back.hasExitTime = true;
        back.exitTime = 0.92f;
        back.duration = 0.12f;
    }

    private static AnimatorState FindState(Dictionary<string, AnimatorState> states, string name)
    {
        if (states.TryGetValue(name, out AnimatorState exact)) return exact;
        return states.FirstOrDefault(p => p.Key.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0).Value;
    }

    private static string FindFbxContaining(string folder, string token)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return null;
        return AssetDatabase.FindAssets("t:Model", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) &&
                                 p.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static string FindAnyFbx(string folder)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return null;
        return AssetDatabase.FindAssets("t:Model", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase));
    }
}
#endif
