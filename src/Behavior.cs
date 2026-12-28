using System.Collections.Generic;
using System.Linq;
using ChuloDesktopMate.Platform;
using Godot;

namespace ChuloDesktopMate;

/// <summary>Decides what the character does and moves it accordingly.</summary>
public sealed class Behavior
{
    private const float Gravity = 25f;
    private const float MaxFallSpeed = 25f;
    private const float JumpClearance = 0.3f;
    private const float ArrivalDistance = 0.05f;
    // Fractions of the character height.
    private const float SeatThickness = 0.05f;
    private const float SeatedHeadroom = 0.5f;
    private const float SideMargin = 0.25f;

    private readonly Character _character;
    private readonly IWindowProvider _windows;
    private readonly OverlaySpace _space;

    private State _state = State.Idle;
    private float _timer = 1f;
    private float _verticalSpeed;
    private float _walkTarget;
    private string? _windowId;
    private float _seatOffset;
    private bool _swingingFeet;

    public Behavior(Character character, IWindowProvider windows, OverlaySpace space)
    {
        _character = character;
        _windows = windows;
        _space = space;
        character.Position = new Vector3(0f, space.Floor, 0f);
    }

    private enum State { Idle, Walk, Jump, Sit, Fall }

    /// <summary>Advances the current state. Call it after the animations are updated.</summary>
    public void Update(float delta)
    {
        _timer -= delta;
        switch (_state)
        {
            case State.Idle: UpdateIdle(); break;
            case State.Walk: UpdateWalk(delta); break;
            case State.Jump: UpdateJump(delta); break;
            case State.Sit: UpdateSit(); break;
            case State.Fall: UpdateFall(delta); break;
        }
    }

    private void StartIdle()
    {
        _state = State.Idle;
        _timer = (float)GD.RandRange(3.0, 8.0);
        _windowId = null;
        _character.Face(0f);
        _character.Play(BodyAnimation.Idle);
    }

    /// <summary>Chooses the next destination when the rest ends: a window if there is one, or a random spot.</summary>
    private void UpdateIdle()
    {
        if (_timer > 0f)
            return;

        Rect2? window = null;
        foreach (WindowInfo candidate in _windows.GetFloatingWindows())
        {
            Rect2 edge = ToWorld(candidate);
            if (!CanSitOn(edge))
                continue;
            _windowId = candidate.Id;
            window = edge;
            break;
        }

        float limit = _space.Width / 2f - _character.Height * SideMargin;
        _walkTarget = window is { } target
            ? Mathf.Clamp(target.GetCenter().X, -limit, limit)
            : (float)GD.RandRange(-limit, limit);
        _state = State.Walk;
        _character.Play(BodyAnimation.Walk);
    }

    private void UpdateWalk(float delta)
    {
        float distance = _walkTarget - _character.Position.X;
        if (Mathf.Abs(distance) > ArrivalDistance)
        {
            _character.Face(Mathf.Sign(distance));
            float step = Mathf.MoveToward(_character.Position.X, _walkTarget, _character.WalkSpeed * delta);
            MoveTo(step, _space.Floor);
        }
        else if (FindWindow() is { } window && CanSitOn(window) && IsAbove(window))
        {
            StartJump(window);
        }
        else
        {
            StartIdle();
        }
    }

    private void StartJump(Rect2 window)
    {
        _state = State.Jump;
        _seatOffset = _character.Position.X - window.Position.X;
        float rise = window.End.Y - _character.Position.Y + JumpClearance;
        _verticalSpeed = Mathf.Sqrt(2f * Gravity * Mathf.Max(rise, JumpClearance));
        _character.Face(0f);
        _character.Play(BodyAnimation.Fall);
    }

    private void UpdateJump(float delta)
    {
        if (FindWindow() is not { } window)
        {
            StartFall();
            return;
        }

        ApplyGravity(delta);
        if (_verticalSpeed < 0f && _character.Position.Y <= window.End.Y)
            StartSit();
    }

    private void StartSit()
    {
        _state = State.Sit;
        _swingingFeet = false;
        _timer = NextSwingDelay() + _character.DurationOf(BodyAnimation.SitDown);
        _character.Play(BodyAnimation.SitDown);
        UpdateSit();
    }

    /// <summary>Keeps the character on the window edge and swings its feet from time to time.</summary>
    private void UpdateSit()
    {
        if (FindWindow() is not { } window)
        {
            _verticalSpeed = 0f;
            StartFall();
            return;
        }

        if (_timer <= 0f)
        {
            _swingingFeet = !_swingingFeet;
            _timer = _swingingFeet ? _character.DurationOf(BodyAnimation.SwingFeet) * GD.RandRange(2, 4) : NextSwingDelay();
            if (_swingingFeet)
                _character.Play(BodyAnimation.SwingFeet);
            else
                _character.HoldEnd(BodyAnimation.SitDown);
        }

        // The hips rest on the edge once seated; until then the feet stand on it.
        float seated = _character.HipsHeight - _character.Height * SeatThickness;
        float progress = Mathf.SmoothStep(0f, 1f, _swingingFeet ? 1f : _character.Progress);
        MoveTo(window.Position.X + Mathf.Clamp(_seatOffset, 0f, window.Size.X), window.End.Y - seated * progress);
    }

    private void StartFall()
    {
        _state = State.Fall;
        _windowId = null;
        _character.Play(BodyAnimation.Fall);
    }

    private void UpdateFall(float delta)
    {
        ApplyGravity(delta);
        if (_character.Position.Y > _space.Floor)
            return;
        MoveTo(_character.Position.X, _space.Floor);
        StartIdle();
    }

    private void ApplyGravity(float delta)
    {
        _verticalSpeed = Mathf.Max(_verticalSpeed - Gravity * delta, -MaxFallSpeed);
        MoveTo(_character.Position.X, _character.Position.Y + _verticalSpeed * delta);
    }

    private void MoveTo(float x, float y) => _character.Position = new Vector3(x, y, 0f);

    /// <summary>Returns the world bounds of the chosen window, or null if it is no longer available.</summary>
    private Rect2? FindWindow() =>
        _windows.GetFloatingWindows().FirstOrDefault(w => w.Id == _windowId) is { } window ? ToWorld(window) : null;

    private bool CanSitOn(Rect2 window) =>
        window.End.Y + _character.Height * SeatedHeadroom <= _space.Ceiling && window.End.Y > _space.Floor;

    private bool IsAbove(Rect2 window) =>
        _character.Position.X >= window.Position.X && _character.Position.X <= window.End.X;

    /// <summary>Converts window bounds to world units; the top edge is at End.Y.</summary>
    private Rect2 ToWorld(WindowInfo window)
    {
        Vector2 topLeft = _space.ToWorld(window.Bounds.Position);
        Vector2 bottomRight = _space.ToWorld(window.Bounds.End);
        return new Rect2(topLeft.X, bottomRight.Y, bottomRight.X - topLeft.X, topLeft.Y - bottomRight.Y);
    }

    private static float NextSwingDelay() => (float)GD.RandRange(4.0, 10.0);
}
