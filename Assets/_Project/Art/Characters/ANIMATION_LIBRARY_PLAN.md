# UNDERGROUND KINGS — Fighter Animation Library

## Goal
Build a reusable, combat-ready animation library for REIGN and IRON JAW. Both characters use the same gameplay state names and combat timing interface, but retain individual movement, attack weight, guard style and reactions.

## First production batch (priority order)

### A. Hand poses and rig validation
- Closed fighting fist (left and right)
- Open/relaxed hand
- Grapple / grab hand
- Hit-react hand
- Verify finger bones are present and correctly mapped before animation production.
- Check that thumb wraps across the fingers and that fingers curl naturally into the palm.
- If the source rig has no finger bones, do not try to fake a closed fist with a hand-only rotation. Correct the rig or create a hand-pose corrective rig first.

### B. Locomotion
- Combat idle loop
- Guard raise / guard lower
- Forward advance
- Backward retreat
- Strafe left / right
- Pivot left / right
- Quick step / dash
- Turn-in-place left / right
- Movement start and stop transitions

### C. Strikes
- Lead jab
- Rear straight / cross
- Lead hook
- Rear hook
- Lead uppercut
- Rear uppercut
- Body jab / body straight
- Heavy strike
- Short two-hit and three-hit combinations
- Miss / recovery variants where needed

### D. Defence
- High guard block
- Body block
- Left and right slip
- Duck / weave
- Lean back
- Parry / counter setup
- Staggered guard recovery

### E. Grappling and impact
- Clinch entry
- Clinch hold
- Push-off / break
- Grab / throw entry and release
- Head hit reaction
- Body hit reaction
- Heavy stagger
- Knockdown
- Grounded downed loop
- Get-up front / get-up back

### F. Match presentation
- Intro / walk-in
- Taunt
- Victory
- Defeat

## Character identity

### REIGN
Fast, compact street-boxing rhythm. Light feet, quick guard recovery, sharp jabs and crosses, slips, pivots and fast combinations. Avoid exaggerated heavyweight wind-ups.

### IRON JAW
Heavy boxing rhythm. Wider base, planted steps, slower guard transitions, powerful hooks and uppercuts, body pressure, strong blocks and weighty hit reactions. Avoid making him merely a scaled-up REIGN.

## Technical export and Unity setup
- Use a consistent humanoid skeleton mapping for both characters wherever their rigs permit.
- Export clips at a consistent frame rate and preserve the same root-motion policy per clip category.
- Keep locomotion clips in-place for the initial networked controller unless a clip is explicitly marked root-motion.
- Use animation events or authored metadata for strike active windows; never treat the full animation duration as the hit window.
- Separate upper-body attack layers from lower-body locomotion only after confirming the rig's avatar mapping and mask behaviour.
- Use transitions with controlled blend times; avoid abrupt snapping between guard, strike and recovery.
- Keep source FBX files untouched. Store retargeted/cleaned clips separately.

## Acceptance checks
1. Fists visibly close in idle, guard and strike poses.
2. No finger collapse, wrist twisting, elbow popping or foot sliding at normal playback speed.
3. Fighter returns to guard after every attack.
4. Left/right attacks are mirrored correctly.
5. REIGN and IRON JAW have visibly different rhythm and weight.
6. Clips remain readable from gameplay camera distance.
7. Test at 30, 60 and 120 FPS playback where possible.
8. Network gameplay uses server-validated attack states and hit windows, not client animation events as authority.

## First test sequence
For each fighter: closed-fist pose → combat idle → advance → jab → cross → return to guard → high block → left slip → knockdown → get-up.
Do not approve the full library until this sequence passes on both rigs.
