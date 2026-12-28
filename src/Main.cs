using System.Collections.Generic;
using ChuloDesktopMate.Platform;
using ChuloDesktopMate.Platform.Hyprland;
using Godot;

namespace ChuloDesktopMate;

/// <summary>Entry point: creates the overlay, the scene, and the desktop access.</summary>
public partial class Main : Node3D
{
    private const float PixelsPerUnit = 100f;
    private const float CharacterPixels = 360f;
    private const string ModelPath = "res://assets/models/Sunna/4903294028872374478.vrm";
    private const string IdlePath = "res://assets/animations/Neutral Idle.fbx";

    private HyprlandDesktop _desktop = null!;
    private IWindowProvider _windows = null!;
    private IOverlayHost _overlay = null!;
    private Character _character = null!;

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
        _character.Target = ToWorld(FindRestingPoint());
        _overlay.SetInteractive(IsCursorOverCharacter());
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && IsCursorOverCharacter())
            _character.React();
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
        AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-15, -15, 0),
            // The MToon shader dims lit surfaces to about 82%.
            LightEnergy = 1.2f,
        });

        _character = new Character
        {
            ModelPath = ModelPath,
            IdlePath = IdlePath,
            Height = CharacterPixels / PixelsPerUnit,
            Target = ToWorld(FindRestingPoint()),
        };
        AddChild(_character);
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

    private bool IsCursorOverCharacter() => _character.Contains(ToWorld(_overlay.GetCursorPosition()));

    /// <summary>Converts overlay pixels to world units, with the origin at the center.</summary>
    private Vector3 ToWorld(Vector2 pixels)
    {
        Vector2 centered = (pixels - (Vector2)_overlay.Size / 2f) / PixelsPerUnit;
        return new Vector3(centered.X, -centered.Y, 0);
    }
}
