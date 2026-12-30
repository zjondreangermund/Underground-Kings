using UnityEngine;

/// <summary>
/// Local animation test driver. Uses the imported clips through the assigned
/// Animator Controller and lets each attack finish instead of cutting it off
/// with guessed fixed durations.
/// </summary>
[DisallowMultipleComponent]
public sealed class UndergroundKingsFighterTestControls : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.6f;
    public float runSpeed = 4.2f;
    public float turnSpeed = 540f;
    public float crossFade = 0.12f;

    [Header("Animator states (must match the controller state names)")]
    public string idleState = "Combat_Idle_Turn_Left";
    public string walkState = "Walking";
    public string runState = "Running";
    public string jabState = "Left_Jab_from_Guard";
    public string hookState = "Left_Short_Hook_from_Guard";
    public string uppercutState = "Right_Uppercut_from_Guard";
    public string comboState = "Punch_Combo";
    public string elbowState = "Elbow_Strike";
    public string kickState = "Spartan_Kick";
    public string blockState = "Block1";
    public string hitState = "Hit_Reaction";
    public string dodgeState = "Stand_Dodge_1";

    private Animator animator;
    private string currentState;
    private float actionRemaining;
    private bool actionPlaying;
    private bool showHelp = true;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogError("UNDERGROUND KINGS: No Animator found under " + name, this);
            enabled = false;
            return;
        }
        animator.applyRootMotion = false;
        Play(idleState, true);
    }

    private void Update()
    {
        if (animator == null) return;
        actionRemaining = Mathf.Max(0f, actionRemaining - Time.deltaTime);
        if (actionPlaying && actionRemaining <= 0f) actionPlaying = false;

        if (Input.GetKeyDown(KeyCode.Tab)) showHelp = !showHelp;
        if (Input.GetKeyDown(KeyCode.R))
        {
            actionPlaying = false;
            Play(idleState, true);
        }

        // Block is held, not a one-shot animation.
        if (!actionPlaying && Input.GetKey(KeyCode.B))
        {
            if (currentState != blockState) Play(blockState, true);
            return;
        }

        if (!actionPlaying)
        {
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (input.sqrMagnitude > 0.01f)
            {
                input.Normalize();
                transform.position += input * (Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed) * Time.deltaTime;
                Quaternion facing = Quaternion.LookRotation(input, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
                Play(Input.GetKey(KeyCode.LeftShift) ? runState : walkState);
            }
            else if (currentState == walkState || currentState == runState || currentState == blockState)
            {
                Play(idleState);
            }
        }

        if (Input.GetKeyDown(KeyCode.J)) Attack(jabState);
        else if (Input.GetKeyDown(KeyCode.K)) Attack(hookState);
        else if (Input.GetKeyDown(KeyCode.L)) Attack(uppercutState);
        else if (Input.GetKeyDown(KeyCode.I)) Attack(comboState);
        else if (Input.GetKeyDown(KeyCode.U)) Attack(elbowState);
        else if (Input.GetKeyDown(KeyCode.O)) Attack(kickState);
        else if (Input.GetKeyDown(KeyCode.H)) Attack(hitState);
        else if (Input.GetKeyDown(KeyCode.Space)) Attack(dodgeState);
    }

    private void Attack(string state)
    {
        float clipLength = FindClipLength(state);
        if (clipLength <= 0f) clipLength = 0.65f;
        actionRemaining = clipLength * 0.92f;
        actionPlaying = true;
        Play(state, true);
    }

    private float FindClipLength(string state)
    {
        if (animator.runtimeAnimatorController == null) return 0f;
        string normalized = Normalize(state);
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            string clipName = Normalize(clip.name);
            if (clipName == normalized || clipName.Contains(normalized) || normalized.Contains(clipName))
                return clip.length;
        }
        return 0f;
    }

    private static string Normalize(string value)
    {
        return value.Replace("_", "").Replace(" ", "").ToLowerInvariant();
    }

    private void Play(string state, bool restart = false)
    {
        if (string.IsNullOrWhiteSpace(state)) return;
        int hash = Animator.StringToHash(state);
        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning("UNDERGROUND KINGS: Animator state not found: " + state, this);
            return;
        }
        if (!restart && currentState == state) return;
        animator.CrossFadeInFixedTime(hash, crossFade, 0, 0f);
        currentState = state;
    }

    private void OnGUI()
    {
        if (!showHelp) return;
        const int width = 300;
        const int height = 224;
        GUI.Box(new Rect(16, Screen.height - height - 16, width, height), "UNDERGROUND KINGS  |  FIGHT TEST");
        GUILayout.BeginArea(new Rect(28, Screen.height - height + 12, width - 24, height - 34));
        GUILayout.Label("MOVE     WASD     |     RUN     SHIFT");
        GUILayout.Label("J  Jab                 K  Hook");
        GUILayout.Label("L  Uppercut        I  Punch combo");
        GUILayout.Label("U  Elbow             O  Kick");
        GUILayout.Label("B  Hold block       H  Hit reaction");
        GUILayout.Label("SPACE  Dodge      R  Combat idle");
        GUILayout.Label("TAB  Hide / show controls");
        GUILayout.EndArea();
    }
}
