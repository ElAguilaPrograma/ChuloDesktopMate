#!/usr/bin/env python3
"""Enables humanoid retargeting for the Mixamo FBX files in assets/animations.

Run it after adding animations, once Godot has imported them, then import again:
    godot-mono --headless --path . --import
    python3 tools/setup_animations.py
    godot-mono --headless --path . --import
"""

from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
RETARGET = (
    '_subresources={"nodes": {"PATH:Skeleton3D": '
    '{"retarget/bone_map": Resource("res://retargeting/mixamo_bone_map.tres")}}}'
)


def main() -> None:
    """Adds the bone map to every animation that has no import overrides yet."""
    for path in sorted((ROOT / "assets/animations").glob("**/*.fbx.import")):
        settings = path.read_text()
        if "_subresources={}" in settings:
            path.write_text(settings.replace("_subresources={}", RETARGET))
            print(f"configured: {path.stem}")
        else:
            print(f"skipped, already customized: {path.stem}")


if __name__ == "__main__":
    main()
