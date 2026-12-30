# UNDERGROUND KINGS — Animation Workbench

## Purpose
Build a separate Animator Controller for each locally imported fighter using the Humanoid animation clips already in the Unity project. The FBX files and textures remain local; this repository contains the editor tooling only.

## Before running
- Import IRON JAW's animation FBXs under `Assets/_Project/Art/Characters/Iron_Jaw/Animations`.
- Import REIGN's animation FBXs under `Assets/_Project/Art/Characters/Reign/Animations`.
- Each animation FBX should use the fighter's existing Humanoid Avatar (Copy From Other Avatar) where appropriate.
- Keep the fighter model's Animator component on the rigged character hierarchy.

## Build
In Unity, use:
- `Underground Kings > Animation Workbench > Build IRON JAW Controller`
- `Underground Kings > Animation Workbench > Build REIGN Controller`

The tool scans the relevant character folder for imported AnimationClip assets, creates a controller in that fighter's `Controllers` folder, maps clips to move categories by clip name, assigns the controller to the matching fighter in the open scene, and configures the local test controls.

## Current keyboard test controls
- WASD: move
- Left Shift: run
- J: jab
- K: hook
- L: uppercut
- I: punch combo
- U: elbow
- O: kick
- Hold B: block
- H: hit reaction
- Space: dodge
- R: combat idle
- Tab: show/hide help

## Important
This is a first-pass local animation workbench, not a finished combat system. It does not create missing motion-capture clips, guarantee that an FBX is well retargeted, or implement hit detection/network authority. Clips are selected by their names, so check the generated mapping in the Unity Console and inspect each move in Play mode. If a category is not found, the corresponding key reports that the move is not mapped yet. The workbench does not upload or commit the user's local FBX assets.
