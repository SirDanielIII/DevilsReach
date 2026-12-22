"""Build the static site using the game's checked-in Unity assets."""
import argparse
from base64 import b64encode
import json
import os
from pathlib import Path
import shutil
import subprocess

from PIL import Image
import hud
import levels
import music
import puzzles
import story

HERE = Path(__file__).resolve().parent
DIST = HERE / "dist"
ASSETS = levels.ASSETS


def export_levels(out):
    files = levels.paths()
    scenes = {4: levels.level("One", files), 8: levels.level("Two", files)}
    sprites = {o["sprite"] for objects in scenes.values() for o in objects if o.get("sprite")}
    sprites.update(["abigail_run1.png", "abigail_run2.png", "abigail_jump.png",
                    "abigail_idle_top.png", "abigail_run1_top 1.png", "abigail_run2_top 1.png",
                    "tumbleweed.png", "spider_2.png", "dirt_lighted_up.png"])
    for path in files.values():
        if path.name in sprites:
            with Image.open(path) as image:
                image.thumbnail((768, 1024), Image.Resampling.LANCZOS)
                image.save(out / path.name)
            sprites.remove(path.name)
    if sprites:
        raise FileNotFoundError(sprites)
    return scenes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--emsdk", type=Path, default=os.getenv("EMSDK", r"C:\Tools\emsdk"))
    parser.add_argument("--zip", action="store_true", help="Also package a static web release")
    args = parser.parse_args()
    out = DIST / "assets"
    out.mkdir(parents=True, exist_ok=True)
    compiler = args.emsdk / "upstream/emscripten" / ("em++.exe" if os.name == "nt" else "em++")
    subprocess.run([compiler, HERE / "game.cpp", "-O3", "--no-entry", "-o", DIST / "game.wasm"],
                   check=True)
    story.build(ASSETS, out)
    puzzles.build(ASSETS, out)
    hud.build(ASSETS, out)
    tracks = music.build(ASSETS, out)
    scenes = export_levels(out)
    shutil.copyfile(ASSETS / "AudioFiles/transition_zone.mp3", out / "transition_zone.mp3")
    for sound in (ASSETS / "SFX").glob("*.mp3"):
        shutil.copyfile(sound, out / sound.name)
    # A local file URL cannot fetch a separate Wasm blob or web fonts in
    # some browsers. Inline these small resources for an extracted ZIP.
    html = (HERE / "index.html").read_text(encoding="utf8")
    for family, name in (("roadstore", "ROADSTORE Dafont.ttf"), ("western", "WEST____.TTF"), ("poppins", "Poppins-Regular.ttf")):
        font = (ASSETS / "TextMesh Pro" / name).read_bytes()
        html = html.replace(f"assets/{family}.ttf", "data:font/ttf;base64," + b64encode(font).decode())
    (DIST / "index.html").write_text(html, encoding="utf8")
    images = sorted(f.name for f in out.iterdir() if f.suffix in (".png", ".webp"))
    data = {"levels": scenes, "tracks": tracks, "images": images,
            "localWasm": b64encode((DIST / "game.wasm").read_bytes()).decode()}
    (DIST / "data.js").write_text("const GAME = " + json.dumps(data, separators=(",", ":")) + ";\n",
                                  encoding="utf8")
    for name in ("story.js", "simulation.js", "platform.js", "main.js"):
        shutil.copyfile(HERE / name, DIST / name)
    if args.zip:
        releases = HERE.parent / "releases"
        releases.mkdir(exist_ok=True)
        shutil.make_archive(str(releases / "Devils_Reach-1.0.0_web"), "zip", DIST)
    print(f"Built {DIST} with {len(tracks)} scenes and {len(images)} images")


if __name__ == "__main__":
    main()
