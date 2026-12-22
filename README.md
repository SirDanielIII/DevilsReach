# DEVIL'S REACH

## Our Game

Our game is a time-traveling western mystery with a unique mix of 2D platformer and 2.5D top-down gameplay. Players explore a Western ghost town as a modern protagonist with
retro-cognition, witnessing past events through a mystical artifact. The game seamlessly transitions between 2D and 2.5D views, enhancing visual storytelling and gameplay depth.

The core of the game involves unraveling century-old mysteries using the artifact to witness historical events, providing critical clues. Puzzle-solving is crucial, requiring
players to think critically and use past knowledge. The blend of 2D platformer and 2.5D top-down views in a Western setting creates a distinctive aesthetic and gameplay experience.
The time-travel and retro-cognition elements offer a fresh twist, engaging players in an immersive story across different eras. This game promises an exciting journey through time,
blending action, exploration, and narrative for mystery, western, and innovative gameplay fans.

## Play and build

Download [v1.0.1 for Windows](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.1/Devils_Reach-1.0.1_win64.zip), extract the archive and run `ABIGAIL.exe` alongside its data folders. The game starts in a movable, resizable window. Press **F11** or **Alt+Enter** to toggle fullscreen. The window returns to its previous size when you exit fullscreen.

For browsers, extract [v1.0.1 for web](https://github.com/SirDanielIII/DevilsReach/releases/download/v1.0.1/Devils_Reach-1.0.1_web.zip) and serve the folder over HTTP. From a local build, run `python -m http.server 8261 --bind 127.0.0.1 --directory Builds/WebGL` and open [the game](http://127.0.0.1:8261/).

Open `ABIGAIL` in Unity **6000.7.1f1** with Windows and Web Build Support. Choose **Build → Devil's Reach → Windows** or **Web**. Both targets use the same scenes and game scripts. To build and package both from the repository root with the editor closed, run

```powershell
python web/unity_build.py --target both
```

The players go into `Builds/Windows` and `Builds/WebGL`. The command also creates `releases/Devils_Reach-1.0.1_win64.zip` and `releases/Devils_Reach-1.0.1_web.zip`.

## How To Contribute

`🪟 FOR WINDOWS` `⚠️ REPOSITORY COLLABORATORS ONLY`

1. Download [Unity Hub](https://unity.com/download) and install editor version `6000.7.1f1`
2. Regarding VCS, we'll be using Git & Git LFS, so go download [GitHub Desktop](https://desktop.github.com/)
3. After making changes, PLEASE create a new branch! The main branch will be updated via pull requests for safety.

## About Us

We are Group 3. 😎
