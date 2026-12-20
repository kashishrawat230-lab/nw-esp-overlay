# nw-esp-overlay architecture

The overlay is split into a very thin bootstrap, a memory engine layer, and a set of
feature modules that all share a single snapshot type through IPC.

## Layers

- **Bootstrap** (`src/NwEspOverlay/Bootstrap`) — preflight, config load, attach, start, shutdown.
- **Engine** (`src/NwEspOverlay/Engine`) — process attach, memory reads, tick loop.
- **Features** (`src/NwEspOverlay/Features`) — `esp`, `aimbot`, `radar` handlers.
- **Shared** (`src/NwEspOverlay/Shared`) — config model, entity model, snapshot contracts.
- **Ipc** (`src/NwEspOverlay/Ipc`) — named pipe server + client used by the overlay UI.
- **Renderer** (`src/NwEspOverlay/Renderer`) — WPF shell + ESP/radar drawing.
- **Native** (`src/NwEspOverlay/Native`) — P/Invoke helpers