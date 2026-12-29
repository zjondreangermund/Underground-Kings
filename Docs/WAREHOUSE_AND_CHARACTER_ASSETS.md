# Warehouse Arena 01 and Character Asset Integration

## Approved direction

- Arena: one complete warehouse environment assembled in Unity 6 from a scene blockout and modular props.
- Fighters: REIGN and IRON JAW are the first two playable character candidates.
- Platforms: PC and console visual target, with mobile scalability and LODs.
- This is an original game. Keep all names, logos, music, clothing marks and character identities original or appropriately licensed.

## Uploaded character archives

The two supplied ZIP archives are source assets and should be retained outside Git history until a large-file storage workflow is configured.

### REIGN
Archive: `Meshy_AI_Hooded_Man_in_Leather_Jacket_20261229_animated_mixamo_All_animation.zip`

Contains:
- `...All_animation.fbx` — animated character export.
- `...character_mixamo.fbx` — separate Mixamo-compatible character export.
- 4K base-colour, metallic, normal and roughness texture maps.

Suggested Unity location after extraction:
`Assets/_Project/Art/Characters/REIGN/Source/`

### IRON JAW
Archive: `Meshy_AI_Titan_Brawler_20261229_animated_mixamo_All_animation.zip`

Contains:
- `...All_animation.fbx` — animated character export.
- `...character_meshyrig.fbx` — separate rigged character export.
- 4K base-colour, metallic, normal and roughness texture maps.

Suggested Unity location after extraction:
`Assets/_Project/Art/Characters/IRON_JAW/Source/`

Do not rename or overwrite the original exports. Keep the full archive as the source of truth.

## Import workflow

1. Extract each ZIP into its suggested `Source` folder.
2. In Unity, select the rigged character FBX and set **Rig > Animation Type = Humanoid**.
3. Use **Avatar Definition = Create From This Model** for the first import.
4. Apply and inspect the Avatar configuration. Fix any red or invalid bone mappings before using the model.
5. Import the all-animation FBX as a separate animation source if it contains clips not present in the rigged-character FBX. Set **Avatar Definition = Copy From Other Avatar** and select the matching character Avatar.
6. Inspect each animation clip, root motion setting, foot contact, hand placement and deformation.
7. Test idle, walk, run, block, light attack, heavy attack, hit reaction and knockdown before treating the rig as production-ready.

The archive names indicate animation/rig exports, but the exact clip list and Avatar compatibility must be verified in Unity. Do not assume every included animation is suitable for combat.

## Geometry and texture targets

REIGN's remeshed Meshy preview reported approximately 99,598 faces with quad topology. Confirm Unity's imported triangle count because face and triangle counts are not always identical.

Keep the original high-detail source. Create separate optimized LOD meshes rather than destructively replacing it:
- LOD0: close combat and character select.
- LOD1: normal gameplay distance.
- LOD2: mobile / reduced graphics.
- LOD3: distant crowd only, if needed.

Use platform-specific texture import overrides. Retain high-resolution source textures, but do not force 4K textures on mobile. Test normal maps and material response under the warehouse lighting.

## Warehouse scene

Run **Underground Kings > Build Warehouse Arena** in the Unity Editor. The editor utility generates an editable blockout scene at:
`Assets/_Project/Scenes/Warehouse_Arena.unity`

The generated scene includes:
- Industrial shell, concrete floor, walls, steel supports and roof beams.
- Open central fighting floor with boundary markings.
- Crowd-control barriers.
- Crates, barrels and backstage table props.
- Fighter spawn transforms named `Spawn_REIGN` and `Spawn_IRON_JAW`.
- Entrance tunnel, industrial fixtures and a first lighting pass.
- Overview camera.

This is a gameplay blockout, not final photorealistic art. Replace or enhance materials, graffiti, spectators, sound, smoke, decals and props after validating scale and combat readability.

## Binary asset storage

The two archives contain large binary FBX and texture files. Do not commit them through GitHub's normal text contents API. Use Git LFS or another approved large-asset store, then keep the Unity source paths above. The repository should hold source code, scene-building tools, manifests and documentation; large model binaries should be stored with an appropriate asset workflow.
