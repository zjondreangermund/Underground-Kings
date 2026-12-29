import { Server } from "colyseus";
import { WebSocketTransport } from "@colyseus/ws-transport";
import { MatchRoom } from "./rooms/MatchRoom.js";

const port = Number(process.env.PORT ?? 2567);
const server = new Server({
  transport: new WebSocketTransport(),
});

server.define("match", MatchRoom).filterBy(["mode"]);

server.listen(port).then(() => {
  console.log(`Underground Kings match server listening on ${port}`);
}).catch((error: unknown) => {
  console.error("Failed to start match server:", error);
  process.exitCode = 1;
});
