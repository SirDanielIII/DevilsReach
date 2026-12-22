# Devil's Reach for desktop browsers

## Original Unity project for WebGL

`web/Devils-Reach-UnityProject.zip` contains a prepared Unity 2022.3.18f1 project. Use this version to run the original C# gameplay and Unity Physics 2D. Compiling requires an activated editor and its matching WebGL Build Support module. This archive contains source, so it needs a build before it can be hosted.

Extract the archive into an empty directory and open the directory containing `Assets`, `Packages` and `ProjectSettings` in Unity. Switch the target to WebGL, then choose **Build → Devil's Reach WebGL** in the editor. Serve the resulting `Builds/WebGL` directory over HTTP.

Alternatively, from the repository root, run the following to prepare and compile a new copy using the editor installed by Unity Hub.

```powershell
python web/unity_build.py
```

The command uses the version from `ABIGAIL/ProjectSettings/ProjectVersion.txt`. Pass `--editor "D:\path\to\Editor\Unity.exe"` for a different installation path or `--prepare-only` to regenerate only the project archive. A successful batch build writes `web/unity-dist` and `web/Devils-Reach-Unity-WebGL.zip`. The build log is `web/unity-build.log`.

The preparation script copies the project without modifying `ABIGAIL`. It disables each button wired to `QuitGame` and leaves `QuitToMainMenu` active. Five C# filenames and their matching metadata filenames are aligned with their MonoBehaviour class names for a clean import. Script contents, GUIDs, prefabs, physics settings, timing and enabled scene order are preserved. The HTML template displays only the Unity canvas. The Unity build uses the compiler shipped with the editor's WebGL module.

## Playable Emscripten port

Extract [Devil's Reach 1.0.0 for web](../releases/Devils_Reach-1.0.0_web.zip) and serve the folder with any static HTTP server. For local play, the build also embeds the fonts and a copy of the Wasm module for browsers that allow opening the extracted `index.html` directly. Use HTTP for consistent saves.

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
