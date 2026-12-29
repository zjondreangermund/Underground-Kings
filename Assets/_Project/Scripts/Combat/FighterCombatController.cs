using UnityEngine;

namespace UndergroundKings
{
    /// <summary>
    /// Initial combat state and action gate. Animation events and authoritative
    /// server responses should drive final hit outcomes; this class does not
    /// decide network damage.
    /// </summary>
    public sealed class FighterCombatController : MonoBehaviour
    {
        [SerializeField] private FighterInputReader input;
        [SerializeField] private float lightAttackCooldown = 0.45f;
        [SerializeField] private float heavyAttackCooldown = 0.9f;

        public FighterCombatState State { get; private set; } = FighterCombatState.Neutral;
        public bool CanAct => State == FighterCombatState.Neutral || State == FighterCombatState.Blocking;

        private float nextLightAttackTime;
        private float nextHeavyAttackTime;

        private void Awake()
        {
            if (input == null) input = GetComponent<FighterInputReader>();
        }

        private void Update()
        {
            if (input == null || !CanAct) return;

            if (input.BlockHeld)
            {
                State = FighterCombatState.Blocking;
                return;
            }

            if (State == FighterCombatState.Blocking)
                State = FighterCombatState.Neutral;

            if (input.ConsumePressed(FighterAction.LightAttack) && Time.time >= nextLightAttackTime)
            {
                nextLightAttackTime = Time.time + lightAttackCooldown;
                State = FighterCombatState.Attacking;
                return;
            }

            if (input.ConsumePressed(FighterAction.HeavyAttack) && Time.time >= nextHeavyAttackTime)
            {
                nextHeavyAttackTime = Time.time + heavyAttackCooldown;
                State = FighterCombatState.Attacking;
                return;
            }

            if (input.ConsumePressed(FighterAction.Grapple)) State = FighterCombatState.Grappling;
            else if (input.ConsumePressed(FighterAction.Dodge)) State = FighterCombatState.Dodging;
        }

        /// <summary>Called by an animation event or a validated gameplay transition.</summary>
        public void ReturnToNeutral()
        {
            if (State == FighterCombatState.Attacking ||
                State == FighterCombatState.Grappling ||
                State == FighterCombatState.Dodging)
                State = FighterCombatState.Neutral;
        }

        /// <summary>Presentation hook for an authoritative hit reaction.</summary>
        public void ApplyHitReaction(bool knockedDown)
        {
            State = knockedDown ? FighterCombatState.KnockedDown : FighterCombatState.Stunned;
        }
    }
}
