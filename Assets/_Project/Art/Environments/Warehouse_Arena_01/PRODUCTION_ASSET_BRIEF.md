# Warehouse Arena 01 — Production Asset Brief

## Visual target
A grounded, photorealistic underground warehouse fight venue. It must read as a complete location, not a greybox. No visible primitive placeholder geometry in the player-facing arena.

## Required environment asset groups

### Architecture
- Concrete floor with believable wear, stains and roughness variation
- Concrete / masonry perimeter walls
- Steel columns, beams and roof trusses
- Industrial roof panels and exposed service runs
- Fighter entrance tunnel and backstage threshold
- Loading-bay doors and secondary service doors

### Lighting
- Industrial high-bay fixtures
- Focused fight-floor spotlights
- Practical wall and backstage lights
- Baked or mixed lighting for static architecture
- A controlled realtime-light budget for dynamic fighters
- Mobile quality variant with reduced shadow and light counts

### Fight-floor and audience
- Modular steel crowd barriers
- Spectator platforms / risers
- Crowd-ready seating or standing zones
- Floor markings and original UNDERGROUND KINGS branding
- Camera-safe clear space around the combat area

### Modular props
- Industrial crates and pallets
- Metal drums / barrels
- Folding tables and chairs
- Tool cabinets and workshop clutter
- Cable reels and work lights
- Breakable prop variants only where gameplay requires them

## Asset standards
- Prefer real, licensed or original production assets with clear usage rights.
- Use physically based materials with albedo/base colour, normal and roughness/metallic maps as appropriate.
- Provide collision meshes separately from render meshes.
- Apply sensible pivots: floor-level for placed props; hinge pivots for doors; centre pivots for rotating props.
- Use LODs and sensible texture resolutions. Keep high-resolution source assets and create optimized runtime variants.
- Avoid excessive unique materials and draw calls; use atlases or shared materials where practical.
- Keep scale in metres and validate doors, barriers and fighter proportions against the character rigs.
- Use modular prefabs so props can be rearranged without editing the main arena scene.

## Unity hierarchy target
- ArenaRoot
  - Architecture
  - FightFloor
  - Lighting
  - Entrance
  - Audience
  - Props
  - Collision
  - Audio
  - SpawnPoints
  - GameplayVolumes

These are organizational groups, not visible placeholder meshes. Populate them with final approved assets before the arena is called production-ready.

## Completion gate
- No greybox / primitive meshes visible in the shipping camera view.
- All visible assets have final materials and appropriate collision.
- Fighter scale and navigation clearance verified in Unity.
- Lighting checked in the gameplay camera and on both fighter materials.
- Performance profile captured for PC and a mobile quality tier.
- Scene opens without missing references or import errors.
