# ChuloDesktopMate

An anime companion that lives on your Linux desktop. It walks along the bottom of the screen, climbs your floating windows, and sits on them.

> Early development. It works only on Hyprland and needs a model and animations that are not included.

## What it does

- Stands and walks along the bottom edge of the screen.
- Jumps to the top edge of a floating window, climbs up, and sits there swinging its feet.
- Follows the window when you move it, and falls when you close it.
- Gets frustrated when a window is too high, and gives up on it for a while.
- Smiles when you click on it. Clicks anywhere else go through to your windows.

## Planned

- Reacting to music.
- Pausing while a fullscreen application is active.
- Lower CPU usage.
- An original model and animations made for this project. See the [animation catalog](desktop-mate-animations.md).
- Other desktop environments.

## Requirements

- Linux with Hyprland. Developed on CachyOS with Hyprland 0.57 and its Lua configuration.
- Godot 4.8, .NET build (`godot-mono` on Arch-based distributions).
- .NET SDK 10 or later.
- Python 3, only to set up animations.

## Setup

1. Clone the repository.
2. Put a VRM model (0.x or 1.0) in `assets/models/` and set its path in `ModelPath`, in `src/Main.cs`.
3. Download these animations from [Mixamo](https://www.mixamo.com) as FBX Binary, without skin, at 30 FPS. Put them in `assets/animations/`:

   | File | Used for |
   | --- | --- |
   | `Neutral Idle.fbx` | Standing |
   | `Walking.fbx` (In Place) | Walking |
   | `Jump To Freehang.fbx` | Jumping and hanging |
   | `Climbing.fbx` | Climbing |
   | `Stand To Sit.fbx` | Sitting down |
   | `Sitting.fbx` | Swinging the feet |
   | `Falling Idle provisional.fbx` | Falling |
   | `Defeated.fbx` | Frustration |

   To use other files, change the `Clips` table in `src/Main.cs`.

4. Import the assets and prepare the animations:

   ```bash
   godot-mono --headless --path . --import
   python3 tools/setup_animations.py
   godot-mono --headless --path . --import
   ```

5. Build and run:

   ```bash
   dotnet build && godot-mono --path .
   ```

Make a window floating and wait a few seconds. Press `Ctrl+C` in the terminal to close the program.

The character appears on the monitor that is focused at startup. The program adds its window rules while it runs and does not modify your Hyprland configuration files.

## How it works

Godot draws the character in a transparent window that covers the monitor. `Behavior` decides what to do, `Character` plays the model and its animations, and everything specific to Hyprland is behind small interfaces in `src/Platform`.

## Credits

- [godot-vrm](https://github.com/V-Sekai/godot-vrm) and its MToon shader, by V-Sekai and contributors, included in `addons/` under the MIT license.

Models and animations are not part of this repository. Check the license of the ones you use.

## License

[MIT](LICENSE)
