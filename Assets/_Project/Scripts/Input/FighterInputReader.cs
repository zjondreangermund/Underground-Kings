using UnityEngine;

namespace UndergroundKings
{
    /// <summary>
    /// Prototype input adapter. Gameplay systems consume actions through this
    /// component so keyboard, gamepad and touch can share one control model.
    /// Replace/augment with Unity Input System action assets in the editor setup.
    /// </summary>
    public sealed class FighterInputReader : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool RunHeld { get; private set; }
        public bool BlockHeld { get; private set; }

        private void Update()
        {
            Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Move = Vector2.ClampMagnitude(Move, 1f);

            Look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            RunHeld = Input.GetKey(KeyCode.LeftShift);
            BlockHeld = Input.GetKey(KeyCode.I);
        }

        public bool ConsumePressed(FighterAction action)
        {
            switch (action)
            {
                case FighterAction.LightAttack: return Input.GetKeyDown(KeyCode.J);
                case FighterAction.HeavyAttack: return Input.GetKeyDown(KeyCode.K);
                case FighterAction.Grapple: return Input.GetKeyDown(KeyCode.L);
                case FighterAction.Dodge: return Input.GetKeyDown(KeyCode.Space);
                case FighterAction.Interact: return Input.GetKeyDown(KeyCode.E);
                default: return false;
            }
        }
    }
}
