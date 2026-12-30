# First Fighting Space — Unity Setup

The first test space is a deliberately simple combat blockout. It gives the team a measured floor, visible boundary, perimeter walls, two opposing spawn markers and basic test lighting while final warehouse art assets are being sourced.

## Create the scene
1. In Unity, create and save a scene as `Assets/_Project/Scenes/Underground_Kings_Test_Arena.unity`.
2. Create an empty GameObject named `TestArenaBuilder`.
3. Add the `UndergroundKingsTestArena` component.
4. From the component context menu choose **Build / Rebuild Test Arena**.
5. Save the scene.

## Fighter placement
- REIGN spawn: (-3, 0, 0), facing across the floor.
- IRON JAW spawn: (3, 0, 0), facing REIGN.
- Drag the rigged fighter FBX prefab/model into the scene and align its feet to y=0 at the matching spawn.
- Do not use the raw FBX as a final prefab until its materials, Animator and scale have been checked.
- Keep both characters outside the boundary line at the start.

## Important
This is a test space, not the finished warehouse environment. The generated floor, boundary and walls are temporary structural geometry and should be replaced with final sourced assets. The spawn objects and dimensions can remain as gameplay layout references.

## Test checklist
- Both fighters stand on the floor with feet at ground level.
- Both face each other.
- Character scale is consistent (approximately human scale in metres).
- Idle animation loops without foot skating.
- Jab and block clips play once and return to guard through the Animator.
- No missing materials, avatar errors or Console exceptions.
