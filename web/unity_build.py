"""Stage a standalone copy of ABIGAIL and optionally compile it with Unity."""
import argparse
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
SOURCE = HERE.parent / "ABIGAIL"
PROJECT = HERE / "Devils-Reach-UnityProject.zip"
VERSION = (SOURCE / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1]
DEFAULT_EDITOR = Path("C:/Program Files/Unity/Hub/Editor") / VERSION / "Editor/Unity.exe"

# On a fresh import Unity looks up these MonoBehaviours by class name.
# Keep the script contents and .meta GUIDs exactly as shipped.
SCRIPT_NAMES = {
    "QuitMenuManager.cs": "QuitMenuController.cs",
    "SpriteManager_Abigail.cs": "SpriteManagerAbigail.cs",
    "Gate.cs": "GateController.cs",
    "HoverEffect.cs": "ButtonHoverEffect.cs",
    "DyamiteTrap.cs": "DynamiteTrap.cs",
}


def disable_quit(scene):
    """Deactivate only the GameObject whose Button calls Application.Quit."""
    blocks = re.split(rb"(?m)(?=^--- !u!)", scene)
    buttons = [b for b in blocks if re.search(rb"(?m)^ +m_MethodName: QuitGame\r?$", b)]
    if len(buttons) != 1 or b"m_OnClick:" not in buttons[0]:
        raise ValueError("Expected one QuitGame button in each enabled scene")
    owner = re.search(rb"m_GameObject: \{fileID: (-?\d+)\}", buttons[0])[1]
    prefix = b"--- !u!1 &" + owner
    index = next(i for i, b in enumerate(blocks) if b.splitlines()[0] == prefix)
    if blocks[index].count(b"  m_IsActive: 1") != 1:
        raise ValueError("Unexpected QuitGame owner")
    blocks[index] = blocks[index].replace(b"  m_IsActive: 1", b"  m_IsActive: 0")
    return b"".join(blocks)


def prepare():
    settings = (SOURCE / "ProjectSettings/EditorBuildSettings.asset").read_text()
    enabled = re.findall(r"  - enabled: 1\n    path: (.+)", settings)
    if len(enabled) != 11 or enabled[0] != "Assets/Scenes/MainMenu.unity":
        raise ValueError("Review changes to the Unity build order")
    seen = set()
    with zipfile.ZipFile(PROJECT, "w", zipfile.ZIP_DEFLATED) as archive:
        for folder in ("Assets", "Packages", "ProjectSettings"):
            for path in (SOURCE / folder).rglob("*"):
                if not path.is_file() or path.name == ".DS_Store":
                    continue
                dest = path.relative_to(SOURCE)
                script = path.name.removesuffix(".meta")
                if script in SCRIPT_NAMES:
                    dest = dest.with_name(path.name.replace(script, SCRIPT_NAMES[script]))
                name = dest.as_posix()
                if name in seen:
                    raise ValueError(f"Duplicate asset {name}")
                seen.add(name)
                if name in enabled:
                    archive.writestr(name, disable_quit(path.read_bytes()))
                elif name == "ProjectSettings/ProjectSettings.asset":
                    data = path.read_bytes().replace(b"webGLTemplate: APPLICATION:Default",
                                                     b"webGLTemplate: PROJECT:Stock")
                    assert b"webGLTemplate: PROJECT:Stock" in data
                    archive.writestr(name, data)
                else:
                    archive.write(path, name)
        archive.write(HERE / "unity/BuildWeb.cs", "Assets/Editor/BuildWeb.cs")
        archive.write(HERE / "unity/index.html", "Assets/WebGLTemplates/Stock/index.html")
    if set(enabled) - seen:
        raise FileNotFoundError(set(enabled) - seen)
    print(f"Prepared {PROJECT} with {len(enabled)} scenes for Unity {VERSION}")


def build(editor):
    if not editor.is_file():
        raise SystemExit(f"Unity {VERSION} is required for compilation. Editor missing at {editor}")
    output = HERE / "unity-dist"
    log = HERE / "unity-build.log"
    with tempfile.TemporaryDirectory(prefix="Reach-", dir=HERE) as work:
        with zipfile.ZipFile(PROJECT) as archive:
            archive.extractall(work)
        subprocess.run([editor, "-batchmode", "-quit", "-projectPath", work,
                        "-buildTarget", "WebGL", "-executeMethod", "BuildWeb.Run",
                        "-logFile", log], env={**os.environ, "DEVILS_REACH_WEB_OUT": str(output)},
                       check=True)
    if not (output / "index.html").is_file() or not list((output / "Build").glob("*.wasm")):
        raise RuntimeError(f"Missing Unity player. See {log}")
    shutil.make_archive(str(HERE / "Devils-Reach-Unity-WebGL"), "zip", output)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--editor", type=Path, default=DEFAULT_EDITOR)
    parser.add_argument("--prepare-only", action="store_true")
    options = parser.parse_args()
    prepare()
    if not options.prepare_only:
        build(options.editor)
