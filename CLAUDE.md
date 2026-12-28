## ChuloDesktopMate
ChuloDesktopMate is a native Linux program that aims to provide the user with a companion capable of various interactions within their system.

## Goal
Create a native Linux program that serves as a virtual companion, capable of various interactions—such as reacting to specific system events or user clicks.

## Session notes
- `docs/` holds one note per session, named by date (`YYYY-MM-DD.md`): what was done, what is pending, and what was not tested. It is not versioned.
- Read the latest note at the start of a session. Write or update the note of the day when the user closes the session.
- Lasting decisions and instructions go in this file, not only in the notes.

## Build and run
```bash
dotnet build && godot-mono --path .
```
- `assets/models/` and `assets/animations/` are not versioned. Without them the program stops with an error that names the missing file.
- After a fresh clone, or after adding assets, import them first: `godot-mono --headless --path . --import`

## Scope limitations
- The first version must cover only the current system: CachyOS, Hyprland (Wayland).
- Program for Linux only; not for Windows or macOS at the moment.
- One fixed character model; users cannot load their own yet.
- One monitor only.
- The character can only sit on or climb floating windows, not tiled ones.
- Out of scope for now: settings UI, beat detection, hand/hip IK.

## Interactions for the first version
- **Idle and walk:** the character stands and walks along the bottom edge of the screen, which acts as the floor.
- **Click:** the character reacts when the user clicks on it.
- **Reach a window:** the character jumps toward the top edge of a floating window.
  - If it reaches the edge, it climbs up and sits.
  - If it does not, it falls, gets frustrated, and gives up on that window for a while.
- **Sit on a window:** the character sits on the top edge and moves its feet occasionally.
  - If the window moves or is resized, the character follows the edge.
  - If the window closes, is hidden, stops floating, or its workspace is no longer visible, the character falls to the floor.
- **Music:** the character reacts in a simple way while music is playing, and stops when it is paused.

## Considerations
- Anything that can be implemented in a generic way (working across all desktop environments, not just Hyprland) should always be implemented as such.
- If a feature requires a desktop-specific implementation, it should be implemented for Hyprland first, with a note indicating that the functionality is desktop-specific.
- Cap rendering at 30-60 FPS, and pause it while a fullscreen application is active.

## Rules
- Always use English for the names of classes, methods, properties, variables, files, and folders, as well as for comments and commit messages.
- Do not leave comments that refer to CLAUDE.md; 
- Leave only brief comments in critical areas only when necessary, document functions with concise summaries, and explain what the method does.
- Just avoid overly long summaries.

## Commit guidelines

- Do not generate or include a link to the conversation.
- Do not list yourself as a co-author.
- Only include the message, following the style of previous commits.
- Only commit when the user instructs you to do so.
- Short commit messages.

## Architecture
- The code must be clear; nothing should be created unless it is going to be used or is otherwise necessary.
- There should be a single starting point: Godot owns the process, so the `Main` node of the main scene is the sole entry point. Its `_Ready()` creates and connects everything else.
- Behavior is shared across all desktops. Only access to the desktop is abstracted, through small interfaces.
- `Behavior` must not know which desktop is running.

```text
Main                    creates and connects everything
├── Character           model, animations, movement
├── Behavior            state machine (idle, walk, jump, climb, sit, fall, frustrated)
├── OverlaySpace        overlay pixels to world units
└── Platform
    ├── IWindowProvider → HyprlandDesktop      (desktop-specific, floating windows)
    ├── IOverlayHost    → HyprlandDesktop      (desktop-specific, overlay placement and cursor)
    └── IMusicMonitor   → MprisMusicMonitor    (generic, MPRIS over D-Bus; planned)
```

Example: `Behavior` decides to sit and asks `IWindowProvider` for the floating windows. Supporting another desktop means adding another `IWindowProvider` implementation, without touching the behavior.

## Overlay window
- Transparent, borderless window covering the monitor; the character moves inside it.
- Run Godot with its native Wayland driver. Clicks must pass through everywhere except on the character.
- Godot has no layer-shell support, so Hyprland window rules keep the overlay floating, pinned, and unfocused. The program registers them at runtime; never modify the user's Hyprland config.
- Do not use Godot's mouse passthrough: Hyprland still sends clicks to the overlay, and the polygon version is processed pixel by pixel on Wayland. Toggle Hyprland's `no_focus` property instead, depending on whether the cursor is over the character.
- Use an orthographic camera, so screen pixels map directly to world units.
- Hyprland has no documented event for dragging or resizing windows: poll window geometry, faster while the character is on a window and slower otherwise. Never block the render thread.

## 3D model and animations
- Style: anime.
- Model format: VRM (humanoid skeleton, facial expressions, hair and clothing physics), imported with the godot-vrm addon.
- Animations are separate from the model and retargeted to its humanoid skeleton.
- `desktop-mate-animations.md` is the catalog of planned animations, with clip names and priorities.
- Check the license of every model and animation before adding it, especially for redistribution.

- Do not commit test models or animations. The demo model will be made for the project.
- `BodyClip` entries in `Main.cs` say which file, and which section of it, each `BodyAnimation` uses.
- While on a window, `Behavior` keeps a support point (hands, feet, or hips) on the edge, using the real pose. Clips need a clear support point and matching start and end poses.
- Keep body and expression players separate, so a facial expression does not interrupt the body.

### Adding a Mixamo animation
1. Download it as FBX Binary, without skin, 30 FPS, no keyframe reduction, and "In Place" if offered.
2. Put it in `assets/animations/` and run:
   ```bash
   godot-mono --headless --path . --import
   python3 tools/setup_animations.py
   godot-mono --headless --path . --import
   ```
   The first import creates the settings files. The script adds `retargeting/mixamo_bone_map.tres` to the new ones and skips those already customized. The second import applies the retargeting.
3. Add the `BodyAnimation` value and its `BodyClip`.

The script only handles `.fbx` files with Mixamo bone names. Another skeleton needs its own bone map.

## Stack
- Language: C#
- Engine: Godot 4.8 (.NET build, `godot-mono`)
- Scripts: Primarily in C#; Python is used if necessary.
- UI: not required for the first version. Avalonia UI is the candidate for later; compare it with Godot's built-in UI before adopting it.

## Roadmap
1. Technical prototype: a transparent overlay with a cube that follows a floating window and lets clicks through.
2. VRM model with idle animation and click reaction.
3. Walk, sit, move feet, and fall.
4. Jump, climb, and frustration.
5. Music reaction.

Steps 1 to 4 work, with some provisional animations.
