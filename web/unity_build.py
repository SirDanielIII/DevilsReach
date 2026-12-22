"""Build Devil's Reach using the Unity editor and package the resulting players."""
import argparse
import os
from pathlib import Path
import subprocess
import zipfile

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "ABIGAIL"
BUILDS = ROOT / "Builds"
RELEASES = ROOT / "releases"
VERSION = (SOURCE / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1]
GAME_VERSION = next(line.split()[1] for line in (SOURCE / "ProjectSettings/ProjectSettings.asset")
                    .read_text().splitlines() if line.startswith("  bundleVersion:"))
DEFAULT_EDITOR = Path("C:/Program Files/Unity/Hub/Editor") / VERSION / "Editor/Unity.exe"


def prepare():
    """Export the editable project without Unity's generated files."""
    project = ROOT / "web/Devils-Reach-UnityProject.zip"
    with zipfile.ZipFile(project, "w", zipfile.ZIP_DEFLATED) as archive:
        for folder in ("Assets", "Packages", "ProjectSettings"):
            for path in (SOURCE / folder).rglob("*"):
                if path.is_file() and path.name != ".DS_Store":
                    archive.write(path, path.relative_to(SOURCE))
    print(f"Prepared {project} for Unity {VERSION}")


def package(platform):
    windows = platform == "windows"
    output = BUILDS / ("Windows" if windows else "WebGL")
    required = ["ABIGAIL.exe", "UnityPlayer.dll", "ABIGAIL_Data/globalgamemanagers"] if windows else [
        "index.html", "Build/*.wasm", "Build/*.data", "Build/*.loader.js", "Build/*.framework.js"
    ]
    for pattern in required:
        if not any(output.glob(pattern)):
            raise FileNotFoundError(f"Missing {pattern} in {output}")
    RELEASES.mkdir(exist_ok=True)
    name = "win64" if windows else "web"
    destination = RELEASES / f"Devils_Reach-{GAME_VERSION}_{name}.zip"
    with zipfile.ZipFile(destination, "w", zipfile.ZIP_DEFLATED) as archive:
        for path in output.rglob("*"):
            relative = path.relative_to(output)
            if not path.is_file() or path.suffix == ".pdb":
                continue
            if any(s in relative.parts[0] for s in ("DoNotShip", "DontShipItWithYourGame")):
                continue
            archive.write(path, relative)
    print(f"Packaged {destination}")


def build(editor, platform):
    if not editor.is_file():
        raise SystemExit(f"Unity {VERSION} is required. Editor missing at {editor}")
    BUILDS.mkdir(exist_ok=True)
    target, method, folder = (("Win64", "Windows", "Windows") if platform == "windows"
                              else ("WebGL", "Web", "WebGL"))
    log = BUILDS / f"{platform}.log"
    print(f"Building {target} with Unity {VERSION}. See {log}", flush=True)
    subprocess.run([editor, "-batchmode", "-nographics", "-quit", "-projectPath", SOURCE,
                    "-buildTarget", target, "-executeMethod", f"DevilsReachBuild.{method}",
                    "-logFile", log],
                   env={**os.environ, "DEVILS_REACH_BUILD_DIR": str(BUILDS / folder)}, check=True)
    package(platform)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--editor", type=Path, default=DEFAULT_EDITOR)
    parser.add_argument("--target", choices=("web", "windows", "both"), default="web")
    parser.add_argument("--prepare-only", action="store_true", help="Export the Unity source archive")
    options = parser.parse_args()
    if options.prepare_only:
        prepare()
    else:
        for platform in (("windows", "web") if options.target == "both" else (options.target,)):
            build(options.editor, platform)
