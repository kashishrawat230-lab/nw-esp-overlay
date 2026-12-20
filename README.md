# nw-esp-overlay

**nw-esp-overlay** is a standalone Windows overlay for New World that draws ESP boxes, health bars, and distance tags over players and named mobs. It runs as a separate process, reads entity data from the game's memory with a small ring-buffer reader, and renders through a layered DirectX window that does not touch the game's swapchain. No injector, no DLL to drop into the New World folder.

<p align="center"><img src="docs/screenshots/nw-esp-overlay-main.png" alt="nw-esp-overlay" width="100%" /></p>
<p align="center"><sub>ESP boxes · Health bars · Distance tags · Skeleton overlay · Mob and resource tracking · Show hidden entities — Interval (ms): 16 — [ Apply ] [ Quit ]</sub></p>

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

**[Get New World Hack](../../releases/latest)**


**[Get New World Hack](../../releases/latest)**


**[Get New World Hack](../../releases/latest)**


**[Get New World Hack](../../releases/latest)**


All downloads are published on the official releases page.

**../../releases/latest**

1. Open the releases page above.
2. Click the latest release and download the archive.
3. Extract the archive and run the .exe as administrator.

> [!NOTE]
> The releases page always points to the latest stable build. Third-party mirrors of the archive may be unsafe and are not checked by the maintainer.

**[Get New World Hack](../../releases/latest)**

## Features

- **ESP boxes** drawn from a projected 3D bounding box, rendered in a transparent layered window above the game.
- **Health bars** read from the entity's current HP field, with a threshold color switch at 50 percent.
- **Distance tags** in meters, updated every frame from the local player's world position.
- **Mob and resource tracking** for named mobs and gatherable nodes; names are read from the entity name table via a cached pointer chain.
- **Skeleton overlay** for humanoid entities using the game's bone index list, off by default because it costs extra reads per entity.
- Filter by entity type, distance, and visibility state in `config.json`.
- **Overlay toggle** with a global hotkey (default `Insert`), no injector required.
- **Capture-exclusion flag** set on the overlay window so it does not appear in OBS or Discord captures.
- **Read-only memory access** through `ReadProcessMemory`; nothing is written back into the New World process.
- Frame limiter that sleeps the overlay thread to a set rate; default is 60 FPS.
- Crash log written to `nw-esp-overlay.log` next to the .exe when the reader fails to resolve an offset.

> [!WARNING]
> Using overlay tools in New World can violate Amazon's terms of service and may get your account banned. Use it on a burner account and read the disclaimer before running anything.

## Requirements

- Windows 10 or Windows 11, 64-bit
- Administrator rights (needed to open a handle to the game process)
- Visual C++ Redistributable 2019 or newer (x64)
- DirectX 11 runtime (included with Windows)
- New World running in borderless or windowed mode

## Installation

1. Open the [Download](#download) section and follow the release link.
2. Download the archive for the current release.
3. Extract the archive to a folder you can write to.
4. Right-click the .exe and choose "Run as administrator".
5. Follow the on-screen prompts to pick the display interval and toggle keys.
6. Leave the overlay running while New World is open.

## Usage

1. Launch New World first and wait until you are in the world.
2. Run the .exe as administrator.
3. The overlay window appears with a dim preview and a small control panel.
4. Press `Insert` to show or hide the overlay.
5. Press `F8` to open the settings panel and change filters.
6. Close the process from the tray icon or the panel's Quit button.

```text
nw-esp-overlay
[ ] ESP boxes
[ ] Health bars
[ ] Distance tags
[ ] Skeleton overlay
[ ] Mob and resource tracking
[ ] Show hidden entities

Interval (ms): [ 16 ]
[ Apply ]   [ Quit ]
```

## Configuration

Settings are stored in `config.json` next to the executable.

```json
{
  "enabled": true,
  "hotkey": "Insert",
  "fps_limit": 60,
  "max_distance": 300.0,
  "esp_boxes": true,
  "health_bars": true,
  "skeleton": false,
  "show_hidden": false
}
```

## Links

- Downloads: **../../releases/latest**
- Source code: https://github.com/kashishrawat230-lab/nw-esp-overlay
- Issue tracker: https://github.com/kashishrawat230-lab/nw-esp-overlay/issues

## Building from source

Source is published for transparency. End users should use the ready build; the build script uses MSVC and the vcpkg manifest.

```bash
git clone https://github.com/kashishrawat230-lab/nw-esp-overlay.git
cd nw-esp-overlay
cmake -B build -G "Visual Studio 17 2022" -A x64
cmake --build build --config Release
```

## Roadmap

- [x] Read-only ESP pipeline with entity, health, and distance data
- [x] Layered overlay window with capture exclusion
- [x] `config.json` loader and settings panel
- [ ] Item drop ESP on the ground (waits on a stable offset chain)
- [ ] Configurable per-entity color theme
- [ ] Waypoint drawing based on the game's pin list
- [ ] Not planned: aimbot. New World's camera and server-authoritative hit checks make aimbotting a ban risk that is outside this project's scope.
- [ ] Known issue: skeleton overlay misses some non-humanoid mobs because their bone index list differs from the default layout.

## Disclaimer

This software is provided as is, with no warranty. It uses read-only memory access, but that does not remove the risk of an account ban. You are responsible for how the overlay is used on New World and for the account you use it on. Don't bring it into world PvP or guild content.

## License

MIT License — see the LICENSE file.

**[Get New World Hack](../../releases/latest)**

## Contributing

Open an issue before sending a pull request so the change can be scoped. Match the existing C++ style, keep new offsets documented in the source comments, and test on a fresh install of the current game build.