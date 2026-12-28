## ChuloDesktopMate
ChuloDesktopMate is a native Linux program that aims to provide the user with a companion capable of various interactions within their system.

## Goal
Create a native Linux program that serves as a virtual companion, capable of various interactions—such as reacting to specific system events or user clicks.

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
├── Behavior            state machine (idle, walk, jump, climb, sit, fall, frustrated, dance)
└── Platform
    ├── IWindowProvider → HyprlandDesktop      (desktop-specific, floating windows)
    ├── IOverlayHost    → HyprlandDesktop      (desktop-specific, overlay placement and cursor)
    └── IMusicMonitor   → MprisMusicMonitor    (generic, MPRIS over D-Bus)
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
- Required animations: idle, walk, jump/reach, climb, sit down, sitting, move feet, fall, frustrated, click reaction, dance.
- Check the license of every model and animation before adding it, especially for redistribution.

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
