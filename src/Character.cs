using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace ChuloDesktopMate;

/// <summary>Shows a VRM model and plays its body animations and expressions.</summary>
public partial class Character : Node3D
{
    private const float TurnSpeed = 10f;
    private const float BlendSeconds = 0.3f;
    // Speed at which the planted foot does not slide, measured as hip heights per second.
    private const float WalkStrideRatio = 1.34f;
    // Height of the hands while hanging, measured in hip heights.
    private const float HangReachRatio = 1.94f;
    private const float ReactionSeconds = 1.5f;
    // Fraction of the height, so outstretched arms do not block clicks.
    private const float BodyWidthRatio = 0.35f;
    // Keeps the hands out of wide skirts.
    private const float ArmSpreadDegrees = 18f;
    private const string ReactionExpression = "happy";
    private const string RestExpression = "RESET";
    // Mixamo gives this name to every animation.
    private const string SourceAnimation = "mixamo_com";

    private AnimationPlayer _expressions = null!;
    private AnimationPlayer _body = null!;
    private Skeleton3D _skeleton = null!;
    private int _hips;
    private int[] _hands = [];
    private int[] _feet = [];
    private float _ankleHeight;
    private BodyClip _clip = null!;
    private float _targetYaw;
    private float _reactionLeft;

    /// <summary>Resource path of the VRM model.</summary>
    public required string ModelPath { get; init; }

    /// <summary>Source of each body animation.</summary>
    public required IReadOnlyDictionary<BodyAnimation, BodyClip> Clips { get; init; }

    /// <summary>Height of the character in world units.</summary>
    public required float Height { get; init; }

    /// <summary>Walking speed that matches the stride, in world units per second.</summary>
    public float WalkSpeed { get; private set; }

    /// <summary>Expected height of the hands while hanging, in world units.</summary>
    public float HangReach { get; private set; }

    /// <summary>Current height of the hands above the character origin, in world units.</summary>
    public float HandsHeight => _hands.Average(bone => ToHeight(_skeleton.GetBoneGlobalPose(bone)));

    /// <summary>Current height of the sole of the highest foot, in world units.</summary>
    public float FeetHeight => _feet.Max(bone => ToHeight(_skeleton.GetBoneGlobalPose(bone))) - _ankleHeight;

    /// <summary>Current height of the hips above the character origin, in world units.</summary>
    public float HipsHeight => ToHeight(_skeleton.GetBoneGlobalPose(_hips));

    /// <summary>Progress of the current body animation, from 0 to 1.</summary>
    public float Progress =>
        _body.IsPlaying()
            ? Mathf.Clamp(((float)_body.CurrentAnimationPosition - _clip.Start) / (EndOf(_clip) - _clip.Start), 0f, 1f)
            : 1f;

    public override void _Ready()
    {
        var model = LoadScene(ModelPath).Instantiate<Node3D>();
        AddChild(model);
        _expressions = model.GetNode<AnimationPlayer>("AnimationPlayer");
        model.Scale = Vector3.One * (Height / MeasureHeight(model));

        _skeleton = model.FindChildren("*", nameof(Skeleton3D)).Cast<Skeleton3D>().First();
        _hips = _skeleton.FindBone("Hips");
        _hands = [_skeleton.FindBone("LeftHand"), _skeleton.FindBone("RightHand")];
        _feet = [_skeleton.FindBone("LeftFoot"), _skeleton.FindBone("RightFoot")];
        _ankleHeight = ToHeight(_skeleton.GetBoneGlobalRest(_feet[0]));
        float hipsRest = ToHeight(_skeleton.GetBoneGlobalRest(_hips));
        WalkSpeed = hipsRest * WalkStrideRatio;
        HangReach = hipsRest * HangReachRatio;
        _body = CreateBodyPlayer();
        model.AddChild(_body);
        Play(BodyAnimation.Idle);
    }

    public override void _Process(double delta)
    {
        float step = (float)delta;
        Rotation = new Vector3(0f, Mathf.LerpAngle(Rotation.Y, _targetYaw, 1f - Mathf.Exp(-TurnSpeed * step)), 0f);

        if (_reactionLeft <= 0f)
            return;
        _reactionLeft -= step;
        if (_reactionLeft <= 0f)
            _expressions.Play(RestExpression);
    }

    /// <summary>Blends into a body animation, optionally stretched to last the given seconds.</summary>
    public void Play(BodyAnimation animation, float seconds = 0f)
    {
        _clip = Clips[animation];
        float speed = seconds > 0f ? DurationOf(animation) / seconds : 1f;
        _body.PlaySection(animation.ToString(), _clip.Start, EndOf(_clip), customSpeed: speed);
    }

    /// <summary>Blends into the last pose of a body animation and stays there.</summary>
    public void HoldEnd(BodyAnimation animation)
    {
        Play(animation);
        _body.Seek(EndOf(_clip));
    }

    /// <summary>Returns the length of a body animation in seconds.</summary>
    public float DurationOf(BodyAnimation animation) => EndOf(Clips[animation]) - Clips[animation].Start;

    /// <summary>Turns toward the left (-1), the right (1), or the viewer (0).</summary>
    public void Face(float direction) => _targetYaw = direction * Mathf.Pi / 2f;

    /// <summary>Turns its back to the viewer.</summary>
    public void FaceAway() => _targetYaw = Mathf.Pi;

    /// <summary>Shows a happy face for a moment.</summary>
    public void React() => Express(ReactionExpression, ReactionSeconds);

    /// <summary>Shows a facial expression for the given seconds.</summary>
    public void Express(string expression, float seconds)
    {
        _expressions.Play(expression);
        _reactionLeft = seconds;
    }

    /// <summary>Tells whether a world point is over the body.</summary>
    public bool Contains(Vector3 point)
    {
        Vector3 offset = point - Position;
        return Mathf.Abs(offset.X) <= Height * BodyWidthRatio / 2f && offset.Y >= 0f && offset.Y <= Height;
    }

    /// <summary>Creates the player for body animations, separate from the expressions.</summary>
    private AnimationPlayer CreateBodyPlayer()
    {
        var library = new AnimationLibrary();
        foreach ((BodyAnimation name, BodyClip clip) in Clips)
        {
            // Clips can share a file, so each one edits its own copy.
            var animation = (Animation)LoadAnimation(clip.Path).Duplicate(true);
            animation.LoopMode = clip.Loop ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
            if (clip.SpreadArms)
                SpreadArms(animation, _skeleton);
            if (clip.InPlace)
                RemoveTravel(animation, _skeleton);
            library.AddAnimation(name.ToString(), animation);
        }

        // Deterministic blending resets the bones that an animation does not move.
        var player = new AnimationPlayer { PlaybackDefaultBlendTime = BlendSeconds, Deterministic = true };
        player.AddAnimationLibrary("", library);
        return player;
    }

    private float EndOf(BodyClip clip) =>
        clip.End > 0f ? clip.End : (float)_body.GetAnimation(Clips.First(c => c.Value == clip).Key.ToString()).Length;

    private static void RemoveTravel(Animation animation, Skeleton3D skeleton)
    {
        int track = animation.FindTrack($"%{skeleton.Name}:Hips", Animation.TrackType.Position3D);
        for (int key = 0; key < animation.TrackGetKeyCount(track); key++)
        {
            var position = animation.TrackGetKeyValue(track, key).AsVector3();
            animation.TrackSetKeyValue(track, key, new Vector3(0f, position.Y, 0f));
        }
    }

    private float ToHeight(Transform3D bone) => (GlobalTransform.AffineInverse() * _skeleton.GlobalTransform * bone).Origin.Y;

    /// <summary>Rotates the upper arms of an animation away from the body.</summary>
    private static void SpreadArms(Animation animation, Skeleton3D skeleton)
    {
        float angle = Mathf.DegToRad(ArmSpreadDegrees);
        SpreadArm(animation, skeleton, "LeftUpperArm", angle);
        SpreadArm(animation, skeleton, "RightUpperArm", -angle);
    }

    private static void SpreadArm(Animation animation, Skeleton3D skeleton, string bone, float angle)
    {
        // Animation keys are relative to the parent bone, so the turn is converted to its space.
        int parent = skeleton.GetBoneParent(skeleton.FindBone(bone));
        Quaternion parentRest = skeleton.GetBoneGlobalRest(parent).Basis.GetRotationQuaternion();
        Quaternion spread = parentRest.Inverse() * new Quaternion(Vector3.Back, angle) * parentRest;

        int track = animation.FindTrack($"%{skeleton.Name}:{bone}", Animation.TrackType.Rotation3D);
        for (int key = 0; key < animation.TrackGetKeyCount(track); key++)
        {
            var rotation = animation.TrackGetKeyValue(track, key).AsQuaternion();
            animation.TrackSetKeyValue(track, key, spread * rotation);
        }
    }

    private static Animation LoadAnimation(string path)
    {
        Node scene = LoadScene(path).Instantiate();
        Animation animation = scene.GetNode<AnimationPlayer>("AnimationPlayer").GetAnimation(SourceAnimation);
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
