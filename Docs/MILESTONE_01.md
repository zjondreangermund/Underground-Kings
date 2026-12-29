# Milestone 01 — Online 1v1 Combat Prototype

## Definition of done

A local Unity build can run two fighters in the same arena, and two separate clients can join the same online room and observe synchronized match state.

### Gameplay slice
- Fighter locomotion: idle, walk, run, turn, dodge.
- Combat: light attack, heavy attack, block, grapple attempt, throw placeholder, hit reaction, knockdown/recovery.
- Camera: third-person orbit/follow with target framing.
- Arena: single graybox warehouse, boundaries, spawn points and a small set of marked interactable props.
- Input: keyboard/gamepad abstraction first; touch UI mapped to the same gameplay actions.

### Multiplayer slice
- Room creation/join by room code.
- Two player slots; reject additional players for the prototype.
- Server owns match phase, player slots, health, stamina, and validated combat events.
- Clients send input/intent commands with sequence numbers.
- Server validates cooldowns, range, facing and state before applying damage.
- Reconnection and disconnect handling.
- Basic latency and packet-loss testing.

## Technical architecture

### Unity client
- Presentation and input prediction only.
- Local input is converted into intent messages.
- Remote fighter state is interpolated.
- Combat outcomes and health changes are accepted only from the server.

### Colyseus server
- Owns room membership and authoritative match state.
- Validates attack requests and applies damage.
- Publishes compact state changes.
- Never trusts a client-submitted damage value or final health value.

### Important online-combat note
For a responsive fighting game, the prototype should record input timestamps and sequence IDs and measure round-trip latency. Do not add rollback networking until deterministic simulation and animation/combat rules are stable.

## Suggested implementation order

1. Unity project/settings and package baseline.
2. Fighter input/action model and movement controller.
3. Combat state machine and hit validation interface.
4. Arena blockout and camera.
5. Colyseus room schema and server validation.
6. Unity networking adapter and state interpolation.
7. Two-client test checklist and profiling.

## Performance targets (initial engineering goals)

- PC: target 60 FPS at the prototype quality preset.
- Mobile: scalable settings, target 30 FPS on baseline devices and 60 FPS on capable devices.
- Network: test 50–150 ms RTT with jitter and packet loss; document measured results rather than assuming success.

## Asset policy

Use original or properly licensed assets. Any placeholder character/animation/prop must be clearly marked as placeholder. Final character likenesses, music, voice, logos and branded clothing must be original or properly licensed.
