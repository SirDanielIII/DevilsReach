"""Read the title credits and apply the Unity scene overrides to the cutscene prefab."""
import json

import yaml
from PIL import Image
from levels import read


def documents(path, kind):
    return (doc for tag, doc in read(path).values() if tag == kind)


def dialogue(prefab, scene, sprites):
    data = read(scene)
    instance = next(doc for tag, doc in data.values() if tag == "PrefabInstance")
    overrides = {m["propertyPath"]: m["objectReference"].get("guid", m["value"])
                 for m in instance["m_Modification"]["m_Modifications"]}

    # Unity retains old overrides past the end of shortened arrays.
    lines, ends = [], []
    for i in range(overrides.get("characterDialogues.Array.size", len(prefab))):
        base = prefab[i] if i < len(prefab) else {}
        path = f"characterDialogues.Array.data[{i}]."
        speaker = overrides.get(path + "name", base.get("name"))
        sprite = overrides.get(path + "characterSprite", base.get("characterSprite", {}).get("guid"))
        defaults = base.get("sentences", [])
        for j in range(overrides.get(path + "sentences.Array.size", len(defaults))):
            sentence = overrides.get(path + f"sentences.Array.data[{j}]",
                                     defaults[j] if j < len(defaults) else None)
            if not speaker or not sentence:
                raise ValueError(f"Missing dialogue in {scene.name}, speaker {i}, sentence {j}")
            lines.append([speaker, sprites[sprite], sentence.strip()])
        # Cutscene.cs closes the dialogue box between character blocks, even
        # when the same speaker appears in two consecutive blocks.
        ends.append(len(lines) - 1)
    chapter = {"background": sprites[overrides["m_Sprite"]], "lines": lines, "ends": ends}
    for tag, doc in data.values():
        if tag == "MonoBehaviour" and (doc.get("m_text") or "").startswith("Press SPACE"):
            chapter["prompt"] = doc["m_text"]
    return chapter


def build(assets, out):
    artwork = assets / "Artwork"
    images = {"story_title.png": artwork / "platformingBackground.png"}
    for button in ("1", "1_hover", "2", "2_hover"):
        folder = assets / "Resources/UI" if button.startswith("1") else artwork / "Obstacles"
        images[f"story_button_{button}.png"] = folder / f"ui_button_{button}.png"

    sprites = {}
    for meta in (assets / "Cutscenes").glob("*.png.meta"):
        guid = yaml.safe_load(meta.read_text(encoding="utf-8-sig"))["guid"]
        path = meta.with_suffix("")
        name = "story_" + path.stem.replace(" ", "_") + ".webp"
        sprites[guid] = name
        images[name] = path

    prefab = next(d["characterDialogues"] for d in documents(
        assets / "Prefabs/Cutscene/Cutscene.prefab", "MonoBehaviour") if "characterDialogues" in d)
    settings = next(documents(assets.parent / "ProjectSettings/EditorBuildSettings.asset",
                              "EditorBuildSettings"))
    scenes = [s["path"] for s in settings["m_Scenes"] if s["enabled"]]
    story = {i: dialogue(prefab, assets.parent / path, sprites)
             for i, path in enumerate(scenes) if "/Cutscenes/" in path}
    texts = [d["m_text"] for d in documents(assets / "Scenes/MainMenu.unity", "MonoBehaviour")
             if "m_text" in d]
    credits = {
        "members": next(t for t in texts if " - Game Design" in t),
        "additional": next(t for t in texts if t.startswith("Art and Assets")),
    }
    (out.parent / "dialogue.js").write_text(
        f"const STORY = {json.dumps(story)};\nconst CREDITS = {json.dumps(credits)};\n",
        encoding="utf-8")

    # Keep the transparent margins so portraits share the prefab's baseline and scale.
    used = {s["background"] for s in story.values()}
    used.update(portrait for s in story.values() for _, portrait, _ in s["lines"])
    for name, path in images.items():
        if name.endswith(".webp") and name not in used:
            continue
        with Image.open(path) as image:
            size = (640, 542) if image.height > 1080 else (1280, 720)
            image.thumbnail(size, Image.Resampling.LANCZOS)
            image.save(out / name, quality=90)
