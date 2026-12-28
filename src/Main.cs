using System.Collections.Generic;
using ChuloDesktopMate.Platform;
using ChuloDesktopMate.Platform.Hyprland;
using ChuloDesktopMate.Prototype;
using Godot;

namespace ChuloDesktopMate;

/// <summary>Entry point: creates the overlay, the scene, and the desktop access.</summary>
public partial class Main : Node3D
{
    private const float PixelsPerUnit = 100f;
    private const float CubePixels = 120f;

    private HyprlandDesktop _desktop = null!;
    private IWindowProvider _windows = null!;
    private IOverlayHost _overlay = null!;
    private FollowerCube _cube = null!;

    public override void _Ready()
    {
        // Godot uses the project name as the Wayland app id.
        _desktop = new HyprlandDesktop((string)ProjectSettings.GetSetting("application/config/name"));
        _windows = _desktop;
        _overlay = _desktop;

        _overlay.Attach();
        GetWindow().Size = _overlay.Size;

        CreateScene();
    }

    public override void _Process(double delta)
    {
        _cube.Target = ToWorld(FindRestingPoint()) + Vector3.Up * (_cube.Side / 2f);
        _overlay.SetInteractive(IsCursorOverCube());
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && IsCursorOverCube())
            _cube.React();
    }

    public override void _ExitTree() => _desktop?.Dispose();

    private void CreateScene()
    {
        AddChild(new Camera3D
        {
            Projection = Camera3D.ProjectionType.Orthogonal,
            Size = _overlay.Size.Y / PixelsPerUnit,
            Position = new Vector3(0, 0, 10),
        });
        AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-40, -30, 0) });

        _cube = new FollowerCube { Side = CubePixels / PixelsPerUnit };
        AddChild(_cube);
    }

    /// <summary>Returns the top edge of the latest floating window, or the floor if there is none.</summary>
    private Vector2 FindRestingPoint()
    {
        IReadOnlyList<WindowInfo> windows = _windows.GetFloatingWindows();
        if (windows.Count == 0)
            return new Vector2(_overlay.Size.X / 2f, _overlay.Size.Y);

        Rect2 bounds = windows[0].Bounds;
        return new Vector2(bounds.GetCenter().X, bounds.Position.Y);
    }

    private bool IsCursorOverCube()
    {
        Vector3 offset = ToWorld(_overlay.GetCursorPosition()) - _cube.Position;
        return Mathf.Max(Mathf.Abs(offset.X), Mathf.Abs(offset.Y)) <= _cube.Side / 2f;
    }

    /// <summary>Converts overlay pixels to world units, with the origin at the center.</summary>
    private Vector3 ToWorld(Vector2 pixels)
    {
        Vector2 centered = (pixels - (Vector2)_overlay.Size / 2f) / PixelsPerUnit;
        return new Vector3(centered.X, -centered.Y, 0);
    }
}
