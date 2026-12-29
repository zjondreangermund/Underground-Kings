import { Client, Room } from "colyseus";

type PlayerState = {
  sessionId: string;
  x: number;
  z: number;
  facing: number;
  health: number;
  stamina: number;
  lastActionAt: number;
};

type MatchState = {
  phase: "waiting" | "countdown" | "fighting" | "finished";
  players: Record<string, PlayerState>;
};

const MAX_PLAYERS = 2;
const MAX_HEALTH = 100;
const MAX_STAMINA = 100;
const ATTACK_COOLDOWN_MS = 450;
const LIGHT_DAMAGE = 7;
const HEAVY_DAMAGE = 13;
const MAX_ATTACK_RANGE = 2.1;

export class MatchRoom extends Room {
  private stateData: MatchState = { phase: "waiting", players: {} };

  onCreate() {
    this.maxClients = MAX_PLAYERS;
    this.setMetadata({ mode: "1v1", title: "Underground Kings prototype match" });

    this.onMessage("move", (client, message: { x?: number; z?: number; facing?: number; seq?: number }) => {
      const player = this.stateData.players[client.sessionId];
      if (!player || this.stateData.phase === "finished") return;

      const x = clampNumber(message.x, -1, 1);
      const z = clampNumber(message.z, -1, 1);
      const facing = clampNumber(message.facing, -360, 360);
      if (x === null || z === null || facing === null) return;

      player.x = x;
      player.z = z;
      player.facing = facing;
      this.broadcast("playerState", { sessionId: client.sessionId, x, z, facing, seq: safeSequence(message.seq) });
    });

    this.onMessage("attack", (client, message: { kind?: string; targetSessionId?: string; seq?: number }) => {
      if (this.stateData.phase !== "fighting") return;

      const attacker = this.stateData.players[client.sessionId];
      const target = message.targetSessionId ? this.stateData.players[message.targetSessionId] : undefined;
      if (!attacker || !target || target.sessionId === attacker.sessionId) return;

      const now = Date.now();
      if (now - attacker.lastActionAt < ATTACK_COOLDOWN_MS) return;

      // IMPORTANT: positions in this scaffold are client movement inputs, not validated world coordinates.
      // This proximity check is a prototype placeholder only. Do not expose this server to public ranked play
      // until movement is simulated or validated server-side and combat range uses server-owned positions.
      const distance = Math.hypot(attacker.x - target.x, attacker.z - target.z);
      if (distance > MAX_ATTACK_RANGE) return;

      const damage = message.kind === "heavy" ? HEAVY_DAMAGE : message.kind === "light" ? LIGHT_DAMAGE : 0;
      if (damage <= 0) return;

      attacker.lastActionAt = now;
      target.health = Math.max(0, target.health - damage);
      if (target.health === 0) this.stateData.phase = "finished";

      this.broadcast("combatEvent", {
        attackerSessionId: attacker.sessionId,
        targetSessionId: target.sessionId,
        kind: message.kind,
        damage,
        targetHealth: target.health,
        seq: safeSequence(message.seq),
        serverTime: now
      });
    });

    this.onMessage("startFight", (client) => {
      if (this.clients.length === MAX_PLAYERS && this.stateData.phase === "waiting") {
        this.stateData.phase = "fighting";
        this.broadcast("matchPhase", { phase: "fighting", startedBy: client.sessionId });
      }
    });
  }

  onJoin(client: Client) {
    if (Object.keys(this.stateData.players).length >= MAX_PLAYERS) {
      client.leave(4001, "Match is full");
      return;
    }

    this.stateData.players[client.sessionId] = {
      sessionId: client.sessionId,
      x: this.clients.length === 1 ? -1 : 1,
      z: 0,
      facing: this.clients.length === 1 ? 0 : 180,
      health: MAX_HEALTH,
      stamina: MAX_STAMINA,
      lastActionAt: 0
    };
    client.send("welcome", { sessionId: client.sessionId, phase: this.stateData.phase, players: this.stateData.players });
    this.broadcast("roster", { players: this.stateData.players });
  }

  onLeave(client: Client) {
    delete this.stateData.players[client.sessionId];
    if (this.stateData.phase !== "finished") this.stateData.phase = "waiting";
    this.broadcast("roster", { players: this.stateData.players, disconnected: client.sessionId });
  }
}

function clampNumber(value: unknown, min: number, max: number): number | null {
  if (typeof value !== "number" || !Number.isFinite(value)) return null;
  return Math.max(min, Math.min(max, value));
}

function safeSequence(value: unknown): number | null {
  return typeof value === "number" && Number.isSafeInteger(value) && value >= 0 ? value : null;
}
