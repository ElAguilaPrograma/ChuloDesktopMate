using Godot;

namespace ChuloDesktopMate.Prototype;

/// <summary>Placeholder for the character: a cube that glides to a point and reacts to clicks.</summary>
public partial class FollowerCube : MeshInstance3D
{
    private const float FollowSpeed = 18f;
    private const float SpinDecay = 3f;
    private readonly StandardMaterial3D _material = new() { AlbedoColor = Colors.HotPink };
    private float _spin;

    /// <summary>Side of the cube in world units.</summary>
    public float Side { get; init; } = 1f;

    /// <summary>World position the cube moves toward.</summary>
    public Vector3 Target { get; set; }

    public override void _Ready()
    {
        Mesh = new BoxMesh { Size = Vector3.One * Side, Material = _material };
        Position = Target;
    }

    public override void _Process(double delta)
    {
        float step = (float)delta;
        Position = Position.Lerp(Target, 1f - Mathf.Exp(-FollowSpeed * step));
        RotateY((0.6f + _spin) * step);
        _spin *= Mathf.Exp(-SpinDecay * step);
    }

    /// <summary>Changes color and spins as visible click feedback.</summary>
    public void React()
    {
        _material.AlbedoColor = Color.FromHsv(GD.Randf(), 0.6f, 1f);
        _spin = 20f;
    }
}
