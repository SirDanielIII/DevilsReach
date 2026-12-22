"""Read puzzle colliders, instructions, cameras and bottle groups from ABIGAIL."""
import json
import math
import shutil
from pathlib import Path

from PIL import Image
from levels import read


def overrides(scene):
    return {
        key: {mod["propertyPath"]: mod["value"]
              for mod in value["m_Modification"]["m_Modifications"]}
        for key, (kind, value) in scene.items() if kind == "PrefabInstance"
    }


def documents(scene, kind):
    return (v for t, v in scene.values() if t == kind and "m_GameObject" in v)


def transform(scene, component):
    game = scene[component["m_GameObject"]["fileID"]][1]
    return scene[game["m_Component"][0]["component"]["fileID"]][1]


def cameras(scene):
    result = {}
    for camera in documents(scene, "Camera"):
        name = scene[camera["m_GameObject"]["fileID"]][1]["m_Name"]
        p = transform(scene, camera)["m_LocalPosition"]
        result[name] = [p["x"], p["y"], 360 / camera["orthographic size"]]
    return result


def text_layout(scene):
    # TextMesh Pro margins can extend beyond the nominal RectTransform.
    labels = []
    for label in documents(scene, "MonoBehaviour"):
        text = label.get("m_text", "")
        if text in ("Quit Game", "main menu") or not text:
            continue
        rect = transform(scene, label)
        canvas = scene[rect["m_Father"]["fileID"]][1]
        button = text in ("Continue", "Dismiss")
        if button:
            rect = canvas
            canvas = scene[rect["m_Father"]["fileID"]][1]
        p = rect["m_AnchoredPosition"]
        size = rect["m_SizeDelta"]
        margin = label["m_margin"]
        scale = rect["m_LocalScale"]["x"]
        sx = canvas["m_LocalScale"]["x"] or 2/3
        x = canvas["m_AnchoredPosition"]["x"] + sx * p["x"]
        y = canvas["m_AnchoredPosition"]["y"] + sx * p["y"]
        scale *= sx
        x += (0.5 - rect["m_Pivot"]["x"]) * size["x"] * scale
        y += (0.5 - rect["m_Pivot"]["y"]) * size["y"] * scale
        width = (size["x"] - margin["x"] - margin["z"]) * scale
        x += (margin["x"] - margin["z"]) * scale / 2
        y += (margin["w"] - margin["y"]) * scale / 2
        color = "#" + "".join(f'{round(label["m_fontColor"][k]*255):02x}' for k in "rgb")
        labels.append(dict(text=text, x=x, y=y, size=label["m_fontSize"] * scale, color=color,
                           width=width, height=size["y"] * scale, button=button,
                           uppercase=bool(label["m_fontStyle"] & 32)))
    return labels


def collider(item):
    angle = item.get("m_LocalEulerAnglesHint.z", 0)
    a = math.radians(angle)
    sx, sy = (item.get("m_LocalScale." + axis, 1) for axis in "xy")
    dx = item.get("m_Offset.x", 0) * sx
    dy = item.get("m_Offset.y", 0) * sy
    return [item["m_LocalPosition.x"] + dx*math.cos(a) - dy*math.sin(a),
            item["m_LocalPosition.y"] + dx*math.sin(a) + dy*math.cos(a),
            sx * item.get("m_Size.x", 1), sy * item.get("m_Size.y", 1), angle]


def chapel(scene):
    mirrors, beams, walls = [], [], []
    for key, item in overrides(scene).items():
        name = item["m_Name"]
        if name.startswith("Mirror"):
            mirrors.append(collider(item))
        elif name.startswith("Butte"):
            # Renderer and collider sizes are separate on the church walls.
            for mod in scene[key][1]["m_Modification"]["m_Modifications"]:
                if mod["target"]["fileID"] == 5095972665153823340:
                    item[mod["propertyPath"]] = mod["value"]
            if name in ("Butte (8)", "Butte (12)", "Butte (13)"):
                beams.append(collider(item))
            elif name in ("Butte (9)", "Butte (10)", "Butte (11)", "Butte (14)", "Butte (1)"):
                walls.append(collider(item))
        elif name == "Spotlight":
            transforms = {}
            for mod in scene[key][1]["m_Modification"]["m_Modifications"]:
                transforms.setdefault(mod["target"]["fileID"], {})[mod["propertyPath"]] = mod["value"]
            root = transforms[4707961473473134596]
            lamp = transforms[2062177191581826001]
            light = transforms[5142690044599882064]
            factor = root["m_LocalScale.x"] * lamp["m_LocalScale.x"]
            barrel = collider({**item, **root})
            spotlight = dict(x=root["m_LocalPosition.x"], y=root["m_LocalPosition.y"],
                             offsetX=barrel[0]-root["m_LocalPosition.x"], width=barrel[2],
                             angle=lamp["m_LocalEulerAnglesHint.z"] + light["m_LocalEulerAnglesHint.z"],
                             lampY=root["m_LocalPosition.y"] + root["m_LocalScale.y"]*lamp["m_LocalPosition.y"],
                             lightX=light["m_LocalPosition.x"]*factor,
                             lightY=light["m_LocalPosition.y"]*factor, mass=item["m_Mass"])
        elif name == "Player":
            spawn = [item["m_LocalPosition.x"], item["m_LocalPosition.y"]]
    target = next(documents(scene, "CapsuleCollider2D"))
    tr = transform(scene, target)
    window = [tr["m_LocalPosition"][k] + tr["m_LocalScale"][k]*target["m_Offset"][k] for k in "xy"]
    window.extend(tr["m_LocalScale"][k]*target["m_Size"][k] for k in "xy")
    return dict(mirrors=mirrors, beams=beams, walls=walls, spotlight=spotlight, spawn=spawn,
                window=window, labels=text_layout(scene), cameras=cameras(scene))


def saloon(scene):
    instances = overrides(scene)
    by_name = {o["m_Name"]: (i, o) for i, o in instances.items()}
    # SetColour and CombineColour operate on separate lists of bottle references.
    shelves = []
    for row in "TMB":
        for side in "LR":
            pin = next(key for key, (kind, obj) in scene.items()
                       if kind == "GameObject" and obj.get("m_Name") == side + "Circle" + row)
            obj = next(obj for _, obj in scene.values()
                       if "bottles" in obj and obj["m_GameObject"]["fileID"] == pin)
            p = transform(scene, obj)["m_LocalPosition"]
            target = {scene[ref["fileID"]][1]["m_PrefabInstance"]["fileID"] for ref in obj["bottles"]}
            colours, keep, bottles = [], [], []
            start = 1 if side == "L" else 4
            for column in range(start, start + 3):
                key, bottle = by_name[f"Bottle{row}{column}"]
                colours.append([bottle.get("hiddenColor." + c, 0) for c in "rgb"])
                bottles.append(dict(x=bottle["m_LocalPosition.x"], y=bottle["m_LocalPosition.y"],
                                    box=collider(bottle)))
                if key in target:
                    keep.append(column - start)
            combined = by_name[side + "Bottle" + row][1]
            shelves.append(dict(colours=colours, keep=keep, bottles=bottles, pin=[p["x"], p["y"]],
                                side=[combined["m_LocalPosition.x"], combined["m_LocalPosition.y"]]))
    wood = []
    for name, (_, item) in by_name.items():
        if "Shelf" in name or "Divider" in name:
            wood.append(dict(x=item["m_LocalPosition.x"], y=item["m_LocalPosition.y"],
                             sx=item["m_LocalScale.x"], sy=item["m_LocalScale.y"],
                             sprite="shelf" if "Shelf" in name else "table_top",
                             color=[item["m_Color." + c] for c in "rgb"]))
    return dict(shelves=shelves, wood=wood, labels=text_layout(scene), cameras=cameras(scene))


def build(assets: Path, out: Path):
    light = assets / "Puzzles/LightPuzzle"
    bottles = assets / "Puzzles/BottlePuzzle"
    for folder, names in [
        (light, ["window", "barrel", "lamp_2", "church_background", "incorrectImage"]),
        (bottles, ["bottle_Custom", "bottleFront", "bottleSide", "shelf", "table_top"]),
    ]:
        for name in names:
            shutil.copyfile(folder / (name + ".png"), out / ("puzzle_" + name + ".png"))
    with Image.open(light / "correctImage.tiff") as source:
        source.save(out / "puzzle_correctImage.png")

    data = {2: chapel(read(assets / "Scenes/LightPuzzle.unity")),
            6: saloon(read(assets / "Scenes/BottlePuzzle.unity"))}
    script = Path(__file__).with_suffix(".js").read_text(encoding="utf-8-sig")
    (out.parent / "puzzles.js").write_text(
        f"const puzzleData = {json.dumps(data)};\n" + script, encoding="utf-8")
