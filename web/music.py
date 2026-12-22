"""Export the looping background tracks in Unity build order."""

import re
import shutil
from pathlib import Path


def build(assets: Path, out: Path) -> list[str | None]:
    settings = assets.parent / "ProjectSettings" / "EditorBuildSettings.asset"
    scenes = re.findall(r"  - enabled: 1\n    path: Assets/(.+)", settings.read_text(encoding="utf-8"))
    clips = {}
    for meta in (assets / "AudioFiles").glob("*.mp3.meta"):
        guid = re.search(r"^guid: (\w+)", meta.read_text(encoding="utf-8"), re.MULTILINE)
        clips[guid[1]] = meta.with_suffix("")

    out.mkdir(parents=True, exist_ok=True)
    tracks = []
    exported = {}
    for scene in scenes:
        track = None
        # Unity stores each AudioSource in its own YAML document. Ignore
        # triggered effects such as the transition zone's looping audio.
        for doc in (assets / scene).read_text(encoding="utf-8").split("\n--- "):
            if "\nAudioSource:\n" not in doc or "m_PlayOnAwake: 1" not in doc:
                continue
            if "Loop: 1" not in doc or "Mute: 1" in doc or "m_Enabled: 0" in doc:
                continue
            clip = re.search(r"m_audioClip: \{fileID: \d+, guid: (\w+)", doc)
            if clip and clip[1] in clips:
                guid = clip[1]
                if guid not in exported:
                    exported[guid] = f"music_{len(tracks)}.mp3"
                    shutil.copyfile(clips[guid], out / exported[guid])
                track = exported[guid]
                break
        tracks.append(track)
    return tracks
