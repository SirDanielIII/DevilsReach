# Devil's Reach for desktop browsers

## Unity 6 WebGL build

Extract [Devil's Reach v1.0.1 for web](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.1/Devils_Reach-1.0.1_web.zip) and serve the directory containing `index.html` over HTTP. The browser player uses the C# scripts, Unity Physics 2D and enabled scenes from the Windows build. F11 uses the browser's fullscreen shortcut. Alt+Enter switches fullscreen when the browser permits it.

To rebuild, open `ABIGAIL` in Unity 6000.7.1f1 with Web Build Support installed. Choose **Build → Devil's Reach → Web**. The template displays only the game canvas. During a web build Unity disables buttons wired to `QuitGame` on the packaged scenes. The source scenes, Windows quit buttons and return-to-menu controls are unchanged.

Alternatively, close the editor and run these commands from the repository root.

```powershell
python web/unity_build.py
python -m http.server 8261 --bind 127.0.0.1 --directory Builds/WebGL
```

Open [http://127.0.0.1:8261/](http://127.0.0.1:8261/). The build script reads `ABIGAIL/ProjectSettings/ProjectVersion.txt` and uses Unity Hub's default install location. Pass `--editor "D:\path\to\Editor\Unity.exe"` to override it. The build log is `Builds/web.log`. Use `--target both` to also build Windows or `--prepare-only` to export the editable project to `web/Devils-Reach-UnityProject.zip`.

## Earlier Emscripten prototype

This separate port can still be built from source. For local play, it embeds the fonts and a copy of the Wasm module for browsers that allow opening the extracted `index.html` directly. Use HTTP for consistent saves.

### Build and run on Windows

Run these commands from the repository root with Python 3.10 or newer and an activated Emscripten SDK. This port was built with Emscripten 7.0.4.

```powershell
python -m pip install -r web/requirements.txt
python web/build.py --emsdk C:\Tools\emsdk --zip
python -m http.server 8260 --bind 127.0.0.1 --directory web/dist
```

Open [http://localhost:8260/](http://localhost:8260/). Press Ctrl+C in the server terminal to stop it. To deploy, publish the contents of `web/dist` together with `index.html` at the site root. No server-side game code is required.

## Controls

| Action | Input |
| --- | --- |
| Choose menu item | Click |
| Advance dialogue | Space |
| Walk | A/D or left/right arrows |
| Move through the caves | WASD or arrows |
| Jump | Space |
| Sprint | Left Shift |
| Use compass | R in the golden light or on the return pad at a locked gate |
| Chapel | Move close, tap left Ctrl or click to grab or release, move with A/D, rotate with Z/X, look outside with R |
| Saloon | Click bottles, A/D for side views, R for front view, Space to reset |
| Continue after solving | Click Continue |
| Pause or resume | Esc |
| Return to title | Esc, then click Main Menu |

Progress is saved in browser storage at scene changes, checkpoints and key pickups. Continue resumes at the last checkpoint with saved health and stamina, or at the beginning of the saved puzzle or cutscene. Keep using the same browser, hostname and port. If storage is blocked, the save lasts only until the page closes or reloads.

## Implementation and tests

The port reads the Unity project under `ABIGAIL` at build time. The Python importers resolve the two level layouts, prefab overrides, puzzle data, dialogue, credits, artwork and music. The scene order follows the eleven enabled scenes in the original build. Changes to that order or to scripts and prefab structures may require corresponding updates to the port.

Emscripten compiles `game.cpp` to `game.wasm`. This runs movement, collision, hazards, perspective switches, keys and gates at 50 simulation steps per second. JavaScript manages Canvas rendering, keyboard and mouse input, audio, saves, cutscenes and puzzles. This port approximates the Unity runtime. Movement and jumps use the original prefab values and fixed timestep, but the collision shapes, contact solver, spotlight joint, camera, animation, sounds and rendering can differ. The second cave entrance has extra vertical reach to account for the platform lip in the converted collision map. Use the Unity project for original engine behavior.

After building, run the checks with Node.js 20 or newer.

```powershell
node --test web/level1.test.cjs web/level2.test.cjs web/scenes.test.cjs web/physics.test.cjs
```

The level tests replay inputs from spawn through each gate against the built Wasm module. The scene tests check packaged assets, the local Wasm copy, dialogue progression, puzzle solutions and bottle reset. The physics tests cover movement speed, acceleration, stamina, jump timing, collider dimensions and saved state.
