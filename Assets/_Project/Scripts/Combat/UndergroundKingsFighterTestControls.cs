using UnityEngine;

/// <summary>
/// Local keyboard test driver for the imported fighter. Uses the states already
/// present in the fighter's Animator Controller, so no new controller is required.
/// </summary>
[DisallowMultipleComponent]
public sealed class UndergroundKingsFighterTestControls : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.6f;
    public float turnSpeed = 540f;
    public bool useRootMotionForAttacks = false;

    [Header("Animation state names (must exist in the assigned Animator Controller)")]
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
    private string currentState = "";
    private float actionLock;
    private Vector3 moveInput;
    private bool showHelp = true;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            animator.applyRootMotion = useRootMotionForAttacks;
            Play(idleState, true);
        }
    }

    private void Update()
    {
        if (animator == null) return;

        moveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        bool moving = moveInput.sqrMagnitude > 0.01f;

        if (moving)
        {
            moveInput.Normalize();
            transform.position += moveInput * moveSpeed * Time.deltaTime;
            Quaternion face = Quaternion.LookRotation(moveInput, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, face, turnSpeed * Time.deltaTime);
            if (actionLock <= 0f)
                Play(Input.GetKey(KeyCode.LeftShift) ? runState : walkState);
        }
        else if (actionLock <= 0f && (currentState == walkState || currentState == runState))
        {
            Play(idleState);
        }

        actionLock = Mathf.Max(0f, actionLock - Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Tab)) showHelp = !showHelp;

        if (Input.GetKeyDown(KeyCode.J)) Action(jabState, 0.48f);
        if (Input.GetKeyDown(KeyCode.K)) Action(hookState, 0.55f);
        if (Input.GetKeyDown(KeyCode.L)) Action(uppercutState, 0.65f);
        if (Input.GetKeyDown(KeyCode.I)) Action(comboState, 1.0f);
        if (Input.GetKeyDown(KeyCode.U)) Action(elbowState, 0.65f);
        if (Input.GetKeyDown(KeyCode.O)) Action(kickState, 0.75f);
        if (Input.GetKeyDown(KeyCode.B)) Action(blockState, 0.45f);
        if (Input.GetKeyDown(KeyCode.H)) Action(hitState, 0.55f);
        if (Input.GetKeyDown(KeyCode.Space)) Action(dodgeState, 0.55f);
        if (Input.GetKeyDown(KeyCode.R)) { actionLock = 0f; Play(idleState, true); }
    }

    private void Action(string state, float lockTime)
    {
        actionLock = lockTime;
        Play(state, true);
    }

    private void Play(string state, bool restart = false)
    {
        if (string.IsNullOrWhiteSpace(state) || animator == null) return;
        int hash = Animator.StringToHash(state);
        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning("UNDERGROUND KINGS: Animator state not found: " + state, this);
            return;
        }
        if (!restart && currentState == state) return;
        animator.CrossFadeInFixedTime(hash, 0.08f, 0, 0f);
        currentState = state;
    }

    private void OnGUI()
    {
        if (!showHelp) return;
        const int width = 300;
        const int height = 238;
        GUI.Box(new Rect(16, Screen.height - height - 16, width, height), "UNDERGROUND KINGS  |  FIGHT TEST");
        GUILayout.BeginArea(new Rect(28, Screen.height - height + 12, width - 24, height - 34));
        GUILayout.Label("MOVE     WASD     |     RUN     SHIFT");
        GUILayout.Label("J  Jab                 K  Hook");
        GUILayout.Label("L  Uppercut        I  Punch combo");
        GUILayout.Label("U  Elbow             O  Kick");
        GUILayout.Label("B  Block              H  Hit reaction");
        GUILayout.Label("SPACE  Dodge      R  Combat idle");
        GUILayout.Label("TAB  Hide / show controls");
        GUILayout.Space(6);
        GUILayout.Label("Animations play from your imported Animator Controller.");
        GUILayout.EndArea();
    }
}
