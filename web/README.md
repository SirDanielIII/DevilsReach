# Devil's Reach for desktop browsers

## Play in a browser

Extract the [Unity WebGL v1.0.2 download](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.2/Devils_Reach-1.0.2_web.zip). Open a terminal in the folder containing `index.html` and start a local HTTP server.

```powershell
python -m http.server 8261 --bind 127.0.0.1
```

Open [the game](http://127.0.0.1:8261/) in a desktop browser. Keep the terminal open while playing. Press Ctrl+C in the terminal to stop the server.

The [Unity controls](../README.md#controls) apply to both the browser and [Windows download](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.2/Devils_Reach-1.0.2_win64.zip). F11 uses the browser's fullscreen shortcut. Alt+Enter toggles fullscreen where permitted. Use Esc and choose Main Menu to return to the title. The web build omits Quit Game.

## Build the Unity web player

Open `ABIGAIL` in Unity **6000.7.1f1** with Web Build Support and choose **Build > Devil's Reach > Web**. Both platforms use the same C# gameplay scripts, Unity Physics 2D and scenes.

To build and package the web player from the command line, close the editor and run these commands from the repository root.

```powershell
python web/unity_build.py
python -m http.server 8261 --bind 127.0.0.1 --directory Builds/WebGL
```

The script uses the Unity version in `ABIGAIL/ProjectSettings/ProjectVersion.txt` and Unity Hub's default install location. Pass `--editor "D:\path\to\Editor\Unity.exe"` to override it. The output ZIP is `releases/Devils_Reach-1.0.2_web.zip` and the log is `Builds/web.log`. Use `--target both` to include Windows or `--prepare-only` to export the editable project to `web/Devils-Reach-UnityProject.zip`.

## Earlier Emscripten prototype

The older C++ and JavaScript prototype has its own controls and physics. The instructions below apply only to that prototype. For local play, it embeds the fonts and a copy of the Wasm module for browsers that allow opening the extracted `index.html` directly. Use HTTP for consistent saves.

### Build and run on Windows

Run these commands from the repository root with Python 3.10 or newer and an activated Emscripten SDK. This port was built with Emscripten 7.0.4.

```powershell
python -m pip install -r web/requirements.txt
python web/build.py --emsdk C:\Tools\emsdk
python -m http.server 8260 --bind 127.0.0.1 --directory web/dist
```

Open [http://localhost:8260/](http://localhost:8260/). Press Ctrl+C in the server terminal to stop it. To deploy, publish the contents of `web/dist` together with `index.html` at the site root. No server-side game code is required.

### Prototype controls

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

### Prototype implementation and tests

The port reads the Unity project under `ABIGAIL` at build time. The Python importers resolve the two level layouts, prefab overrides, puzzle data, dialogue, credits, artwork and music. The scene order follows the eleven enabled scenes in the original build. Changes to that order or to scripts and prefab structures may require corresponding updates to the port.

Emscripten compiles `game.cpp` to `game.wasm`. This runs movement, collision, hazards, perspective switches, keys and gates at 50 simulation steps per second. JavaScript manages Canvas rendering, keyboard and mouse input, audio, saves, cutscenes and puzzles. This port approximates the Unity runtime. Movement and jumps use the original prefab values and fixed timestep, but the collision shapes, contact solver, spotlight joint, camera, animation, sounds and rendering can differ. The second cave entrance has extra vertical reach to account for the platform lip in the converted collision map. Use the Unity project for original engine behavior.

After building, run the checks with Node.js 20 or newer.

```powershell
node --test web/level1.test.cjs web/level2.test.cjs web/scenes.test.cjs web/physics.test.cjs
```

The level tests replay inputs from spawn through each gate against the built Wasm module. The scene tests check packaged assets, the local Wasm copy, dialogue progression, puzzle solutions and bottle reset. The physics tests cover movement speed, acceleration, stamina, jump timing, collider dimensions and saved state.
