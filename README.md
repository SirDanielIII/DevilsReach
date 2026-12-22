# DEVIL'S REACH

## Our Game

Our game is a time-traveling western mystery with a unique mix of 2D platformer and 2.5D top-down gameplay. Players explore a Western ghost town as a modern protagonist with
retro-cognition, witnessing past events through a mystical artifact. The game seamlessly transitions between 2D and 2.5D views, enhancing visual storytelling and gameplay depth.

The core of the game involves unraveling century-old mysteries using the artifact to witness historical events, providing critical clues. Puzzle-solving is crucial, requiring
players to think critically and use past knowledge. The blend of 2D platformer and 2.5D top-down views in a Western setting creates a distinctive aesthetic and gameplay experience.
The time-travel and retro-cognition elements offer a fresh twist, engaging players in an immersive story across different eras. This game promises an exciting journey through time,
blending action, exploration, and narrative for mystery, western, and innovative gameplay fans.

## Play v1.0.2

- Download **[Windows 64-bit](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.2/Devils_Reach-1.0.2_win64.zip)**. Extract the whole ZIP and run `ABIGAIL.exe`. Drag the title bar to move the window or its edges to resize it.
- Download **[WebGL for desktop browsers](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.2/Devils_Reach-1.0.2_web.zip)**. Extract the ZIP and [serve the folder over HTTP](web/README.md#play-in-a-browser).

### Saving and finishing

The game saves locally at scene changes and checkpoints. Choose **Main Menu** from the pause screen to save before leaving. **Continue Game** appears when a save is available. It resumes the saved scene or checkpoint with your health, stamina and key. Dialogue and unfinished puzzles restart from the beginning of that scene.

After the final dialogue, press **Space** or click **Main Menu** on the ending screen. **Replay Ending** lets you revisit the final scene. **New Game** replaces your save. Windows and web saves are separate, and the browser keeps progress for the site where you played.

## Controls

Open **Controls** on the main menu for an in-game reference. Both Unity builds use the same gameplay controls.

| Action | Input |
| --- | --- |
| Select a menu item | Click |
| Advance dialogue | Space |
| Walk, sprint, jump | A/D or Left/Right arrows to walk, hold Left Shift to sprint, Space to jump |
| Enter or leave a cave | R when prompted |
| Move in a cave | WASD or arrow keys |
| Use the return pad | R while standing on the pad at a locked gate |
| Move the chapel spotlight | Stand close and tap F to grab it. Walk to move it. Tap F again to release. |
| Aim the spotlight | With the spotlight grabbed, hold Q to rotate counterclockwise or E to rotate clockwise. |
| Preview the chapel window | R to look outside, then R again to return |
| Change saloon view | A/D or Left/Right arrows move one view at a time. Press the opposite direction to return to the front. |
| Break or reset bottles | Click a bottle in the front view. Space resets the bottles. Click Continue after solving. |
| Pause or resume | Esc. Choose Main Menu while paused to return to the title. |
| Toggle fullscreen | F11 or Alt+Enter. Browser support varies. Windows restores your previous window size. |

## Build from source

Open `ABIGAIL` in Unity **6000.7.1f1** with Windows and Web Build Support. Choose **Build > Devil's Reach > Windows** or **Web**. To package both players, close the editor and run this from the repository root.

```powershell
python web/unity_build.py --target both
```

The players go into `Builds/Windows` and `Builds/WebGL`. The ZIPs go into `releases/` as `Devils_Reach-1.0.2_win64.zip` and `Devils_Reach-1.0.2_web.zip`.

## How To Contribute

`🪟 FOR WINDOWS` `⚠️ REPOSITORY COLLABORATORS ONLY`

1. Download [Unity Hub](https://unity.com/download) and install editor version `6000.7.1f1`
2. Regarding VCS, we'll be using Git & Git LFS, so go download [GitHub Desktop](https://desktop.github.com/)
3. After making changes, PLEASE create a new branch! The main branch will be updated via pull requests for safety.

## About Us

We are Group 3. 😎
