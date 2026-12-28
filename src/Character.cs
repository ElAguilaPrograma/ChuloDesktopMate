using System;
using System.Linq;
using Godot;

namespace ChuloDesktopMate;

/// <summary>Shows a VRM model, moves it to a point, and plays its expressions.</summary>
public partial class Character : Node3D
{
    private const float FollowSpeed = 18f;
    private const float ReactionSeconds = 1.5f;
    // Fraction of the height, so outstretched arms do not block clicks.
    private const float BodyWidthRatio = 0.35f;
    private const string ReactionExpression = "happy";
    private const string RestExpression = "RESET";
    // Mixamo gives this name to every animation.
    private const string SourceAnimation = "mixamo_com";
    private const string IdleAnimation = "idle";

    private AnimationPlayer _expressions = null!;
    private float _reactionLeft;

    /// <summary>Resource path of the VRM model.</summary>
    public required string ModelPath { get; init; }

    /// <summary>Resource path of the looping idle animation.</summary>
    public required string IdlePath { get; init; }

    /// <summary>Height of the character in world units.</summary>
    public required float Height { get; init; }

    /// <summary>World position the feet move toward.</summary>
    public Vector3 Target { get; set; }

    public override void _Ready()
    {
        var model = LoadScene(ModelPath).Instantiate<Node3D>();
        AddChild(model);
        _expressions = model.GetNode<AnimationPlayer>("AnimationPlayer");
        model.Scale = Vector3.One * (Height / MeasureHeight(model));
        Position = Target;

        CreateBodyPlayer(model).Play(IdleAnimation);
    }

    public override void _Process(double delta)
    {
        float step = (float)delta;
        Position = Position.Lerp(Target, 1f - Mathf.Exp(-FollowSpeed * step));

        if (_reactionLeft <= 0f)
            return;
        _reactionLeft -= step;
        if (_reactionLeft <= 0f)
            _expressions.Play(RestExpression);
    }

    /// <summary>Shows a happy face for a moment.</summary>
    public void React()
    {
        _expressions.Play(ReactionExpression);
        _reactionLeft = ReactionSeconds;
    }

    /// <summary>Tells whether a world point is over the body.</summary>
    public bool Contains(Vector3 point)
    {
        Vector3 offset = point - Position;
        return Mathf.Abs(offset.X) <= Height * BodyWidthRatio / 2f && offset.Y >= 0f && offset.Y <= Height;
    }

    /// <summary>Creates the player for body animations, separate from the expressions.</summary>
    private AnimationPlayer CreateBodyPlayer(Node3D model)
    {
        var library = new AnimationLibrary();
        library.AddAnimation(IdleAnimation, LoadLoop(IdlePath));

        var player = new AnimationPlayer();
        player.AddAnimationLibrary("", library);
        model.AddChild(player);
        return player;
    }

    private static Animation LoadLoop(string path)
    {
        Node scene = LoadScene(path).Instantiate();
        Animation animation = scene.GetNode<AnimationPlayer>("AnimationPlayer").GetAnimation(SourceAnimation);
        animation.LoopMode = Animation.LoopModeEnum.Linear;
        scene.Free();
        return animation;
    }

    private static PackedScene LoadScene(string path) =>
        ResourceLoader.Exists(path)
            ? GD.Load<PackedScene>(path)
            : throw new InvalidOperationException($"Asset not found or not imported: {path}");

    /// <summary>Returns the height of the model from its origin, in its own units.</summary>
    private static float MeasureHeight(Node3D model) =>
        model.FindChildren("*", nameof(MeshInstance3D), owned: false)
            .Cast<MeshInstance3D>()
            .Max(mesh => mesh.GetAabb().End.Y);
}
