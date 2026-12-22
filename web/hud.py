"""Read the levels' world-space TMP instructions and screen-space HUD."""
import json
import math
from pathlib import Path
import shutil

from levels import read


def colour(rgba):
    return "#" + "".join(f"{round(rgba[c] * 255):02x}" for c in "rgb")


def layout(scene):
    def obj(ref):
        return scene[ref["fileID"]][1]

    def transform(game_object):
        return obj(game_object["m_Component"][0]["component"])

    def world(node):
        # World canvases use the anchored position instead of local X/Y.
        x = y = 0
        sx = sy = 1
        while node:
            pos = node.get("m_AnchoredPosition", node["m_LocalPosition"])
            scale = node["m_LocalScale"]
            x, y = pos["x"] + x * scale["x"], pos["y"] + y * scale["y"]
            sx, sy = sx * scale["x"], sy * scale["y"]
            node = obj(node["m_Father"]) if node["m_Father"]["fileID"] else None
        return x, y, sx, sy

    locked = next(m["objectReference"] for tag, v in scene.values() if tag == "PrefabInstance"
                  for m in v["m_Modification"]["m_Modifications"] if m["propertyPath"] == "noKeyUIElement")
    labels, bars = [], {}
    for tag, v in scene.values():
        if tag == "MonoBehaviour" and v.get("m_text"):
            rect = transform(obj(v["m_GameObject"]))
            canvas = obj(rect["m_Father"])
            parent = obj(canvas["m_Father"])
            if obj(parent["m_GameObject"])["m_Name"] != "Intructables":
                continue
            x, y, sx, sy = world(rect)
            labels.append(dict(text=v["m_text"].rstrip(), x=x, y=y, width=sx * rect["m_SizeDelta"]["x"],
                               size=sy * v["m_fontSize"], italic=bool(v["m_fontStyle"] & 2),
                               colour=colour(v["m_fontColor"]), locked=canvas["m_GameObject"] == locked))
        if tag == "SpriteRenderer" and obj(v["m_GameObject"]).get("m_Name") == "Respawn Pad":
            x, y, w, h = world(transform(obj(v["m_GameObject"])))
            pad = dict(x=x, y=y, w=w, h=h, colour=colour(v["m_Color"]))
        if tag == "GameObject" and v.get("m_Name") == "HUD":
            # The HUD's RectTransforms use centered anchors on a 1920x1080 canvas.
            root = transform(v)
            origin = root["m_LocalPosition"]
            for child in root["m_Children"]:
                rect = obj(child)
                if "m_AnchoredPosition" not in rect:
                    continue
                name = obj(rect["m_GameObject"])["m_Name"].split()[0]
                pos, size = rect["m_AnchoredPosition"], rect["m_SizeDelta"]
                bars[name] = dict(x=960 + origin["x"] + pos["x"], y=540 - origin["y"] - pos["y"],
                                  w=size["x"], h=size["y"])
                if name in ("HealthBar", "StaminaBar"):
                    fill = obj(obj(rect["m_Children"][0])["m_GameObject"])
                    bars[name]["colour"] = colour(next(obj(c["component"])["m_Color"]
                                                       for c in fill["m_Component"]
                                                       if "m_Color" in obj(c["component"])))
                if name == "KeyUI":
                    rotation = rect["m_LocalRotation"]
                    bars[name]["angle"] = -2 * math.atan2(rotation["z"], rotation["w"])
    return dict(labels=labels, bars=bars, pad=pad)


def build(assets, out):
    for part in ("top", "background"):
        shutil.copyfile(assets / f"Artwork/Obstacles/ui_bar_{part}.png", out / f"hud_bar_{part}.png")
    data = {i: layout(read(assets / f"Scenes/Level{name}.unity")) for i, name in [(4, "One"), (8, "Two")]}
    script = Path(__file__).with_suffix(".js").read_text(encoding="utf-8")
    (out.parent / "hud.js").write_text(f"const hudData = {json.dumps(data)};\n" + script, encoding="utf-8")
