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

    private const string AnimationFolder = "res://assets/animations/";
    private const string JumpPath = AnimationFolder + "Jump To Freehang.fbx";

    private static readonly Dictionary<BodyAnimation, BodyClip> Clips = new()
    {
        [BodyAnimation.Idle] = new(AnimationFolder + "Neutral Idle.fbx") { Loop = true, SpreadArms = true },
        [BodyAnimation.Walk] = new(AnimationFolder + "Walking.fbx") { Loop = true, SpreadArms = true },
        [BodyAnimation.Crouch] = new(JumpPath, 0f, 0.6f) { InPlace = true },
        [BodyAnimation.Leap] = new(JumpPath, 0.6f, 1.33f) { InPlace = true },
        [BodyAnimation.Hang] = new(JumpPath, 1.33f, 2.46f) { InPlace = true },
        [BodyAnimation.Climb] = new(AnimationFolder + "Climbing.fbx", 1.9f, 4f) { InPlace = true },
        [BodyAnimation.SitDown] = new(AnimationFolder + "Stand To Sit.fbx"),
        [BodyAnimation.SwingFeet] = new(AnimationFolder + "Sitting.fbx") { Loop = true },
        [BodyAnimation.Fall] = new(AnimationFolder + "Falling Idle provisional.fbx") { Loop = true },
        [BodyAnimation.Frustrated] = new(AnimationFolder + "Defeated.fbx") { SpreadArms = true },
    };

    private HyprlandDesktop _desktop = null!;
    private IOverlayHost _overlay = null!;
    private Character _character = null!;
    private OverlaySpace _space = null!;
    private Behavior _behavior = null!;

    public override void _Ready()
    {
        // Godot uses the project name as the Wayland app id.
        _desktop = new HyprlandDesktop((string)ProjectSettings.GetSetting("application/config/name"));
        _overlay = _desktop;

        _overlay.Attach();
        GetWindow().Size = _overlay.Size;

        // Runs after the animations, so the seat follows the current pose.
        ProcessPriority = 1;
        _space = new OverlaySpace(_overlay.Size, PixelsPerUnit);
        CreateScene();
        _behavior = new Behavior(_character, _desktop, _space);
    }

    public override void _Process(double delta)
    {
        _behavior.Update((float)delta);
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
            Size = _space.Height,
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
            Clips = Clips,
            Height = CharacterPixels / PixelsPerUnit,
        };
        AddChild(_character);
    }

    private bool IsCursorOverCharacter()
    {
        Vector2 cursor = _space.ToWorld(_overlay.GetCursorPosition());
        return _character.Contains(new Vector3(cursor.X, cursor.Y, 0f));
    }
}
