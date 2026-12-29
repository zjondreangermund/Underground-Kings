# Colyseus Match Server

This folder is the planned authoritative multiplayer service for Milestone 01.

## Responsibilities
- Create/join a private 1v1 room.
- Enforce a two-player capacity.
- Track match phase, player slots, health and stamina.
- Validate attack intent using server-owned cooldowns, range, facing and combat state.
- Broadcast accepted state changes to clients.

## Setup

Use a current supported Node.js LTS release.

```bash
npm install
npm run dev
```

The server implementation and lockfile will be added in the next networking task after confirming the chosen Colyseus major version and Unity SDK compatibility. Do not store room credentials or deployment secrets in source control.
