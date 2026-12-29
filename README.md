# UNDERGROUND KINGS

An original photorealistic street-fighting game inspired by the atmosphere and competitive energy of classic urban fighting games.

## Current development target

**Milestone 01 — Online 1v1 combat prototype**

- Unity 6 project foundation (PC + Android/iOS)
- Third-person fighter movement and camera
- Combat state machine and input abstraction
- Animation integration points for licensed/custom animation assets
- Colyseus-backed online room prototype (server-authoritative match state)
- One graybox underground warehouse arena

## Project structure

```
Assets/
  _Project/
    Art/
    Audio/
    Materials/
    Prefabs/
      Fighters/
      Arena/
    Scenes/
    Scripts/
      Camera/
      Combat/
      Core/
      Input/
      Networking/
      UI/
    Settings/
    Tests/
Packages/
ProjectSettings/
Server/
  colyseus/
Docs/
```

## Getting started

1. Install Unity 6 (use the latest Unity 6 LTS available to the team).
2. Open this repository folder with Unity Hub after the Unity project settings and packages are committed.
3. Open the milestone scene at `Assets/_Project/Scenes/Prototype_Arena.unity` once the scene has been created in the Unity Editor.
4. For multiplayer, see `Server/colyseus/README.md`.

> Note: Unity scene and package resolution are editor-managed. The first milestone begins with source foundations and setup documentation; verify the project in the Unity Editor before calling it a playable build.

## Design principles

- Original characters, names, music, arenas, UI, and story.
- No reuse of Def Jam trademarks, characters, audio, likenesses, or proprietary assets.
- Responsive controls across keyboard/gamepad and touch.
- Server-authoritative match outcomes; clients send player intent, not trusted damage results.
- Photorealistic presentation on capable PC hardware with scalable mobile quality tiers.

## Status

- Milestone 01 source foundation committed.
- Warehouse Arena 01 editor blockout builder added on `feature/warehouse-arena-01`.
- REIGN and IRON JAW source asset import instructions documented.

The warehouse scene is generated from the Unity Editor menu; it has not yet been opened or validated in a local Unity Editor.
