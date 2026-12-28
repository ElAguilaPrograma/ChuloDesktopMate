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
    private const float HopClearance = 0.3f;
    private const float MinLeapSeconds = 0.35f;
    private const float CatchDistance = 0.4f;
    private const float SettleSpeed = 12f;
    private const float GiveUpSeconds = 60f;
    private const float ArrivalDistance = 0.05f;
    // Fractions of the character height.
    private const float MaxJumpHeight = 1f;
    private const float SeatThickness = 0.05f;
    private const float SeatedHeadroom = 0.5f;
    private const float SideMargin = 0.25f;

    private readonly Character _character;
    private readonly IWindowProvider _windows;
    private readonly OverlaySpace _space;

    // Windows that were too high, with the time when they can be tried again.
    private readonly Dictionary<string, float> _givenUp = [];

    private State _state = State.Idle;
    private float _time;
    private float _timer = 1f;
    private float _verticalSpeed;
    private float _walkTarget;
    private string? _windowId;
    private float _seatOffset;
    private bool _swingingFeet;
    private bool _missed;
    private float _leapSeconds;
    private float _leapRise;
    private float _settle;

    public Behavior(Character character, IWindowProvider windows, OverlaySpace space)
    {
        _character = character;
        _windows = windows;
        _space = space;
        character.Position = new Vector3(0f, space.Floor, 0f);
    }

    /// <summary>Farthest distance from the center that keeps the character on screen.</summary>
    private float WalkLimit => _space.Width / 2f - _character.Height * SideMargin;

    private enum State { Idle, Walk, Crouch, Leap, Hang, Climb, Hop, Sit, Fall, Frustrated }

    /// <summary>Advances the current state. Call it after the animations are updated.</summary>
    public void Update(float delta)
    {
        _timer -= delta;
        _time += delta;
        _settle *= Mathf.Exp(-SettleSpeed * delta);
        switch (_state)
        {
            case State.Idle: UpdateIdle(); break;
            case State.Walk: UpdateWalk(delta); break;
            case State.Crouch: UpdateCrouch(); break;
            case State.Leap: UpdateLeap(); break;
            case State.Hang: UpdateHang(); break;
            case State.Climb: UpdateClimb(); break;
            case State.Hop: UpdateHop(delta); break;
            case State.Sit: UpdateSit(); break;
            case State.Fall: UpdateFall(delta); break;
            case State.Frustrated: if (_character.Progress >= 1f) StartIdle(); break;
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

        _windowId = _windows.GetFloatingWindows().FirstOrDefault(w => IsWorthTrying(w.Id, ToWorld(w)))?.Id;
        _walkTarget = (float)GD.RandRange(-WalkLimit, WalkLimit);
        _state = State.Walk;
        _character.Play(BodyAnimation.Walk);
    }

    private void UpdateWalk(float delta)
    {
        // The window can move while the character walks toward it.
        if (FindWindow() is { } destination)
            _walkTarget = Mathf.Clamp(destination.GetCenter().X, -WalkLimit, WalkLimit);

        float distance = _walkTarget - _character.Position.X;
        if (Mathf.Abs(distance) > ArrivalDistance)
        {
            _character.Face(Mathf.Sign(distance));
            float step = Mathf.MoveToward(_character.Position.X, _walkTarget, _character.WalkSpeed * delta);
            MoveTo(step, _space.Floor);
        }
        else if (FindWindow() is { } window && IsAbove(window))
        {
            _seatOffset = _character.Position.X - window.Position.X;
            if (window.End.Y - _space.Floor < _character.HangReach)
                StartHop(window);
            else
                StartCrouch();
        }
        else
        {
            StartIdle();
        }
    }

    private void StartCrouch()
    {
        _state = State.Crouch;
        _character.FaceAway();
        _character.Play(BodyAnimation.Crouch);
    }

    private void UpdateCrouch()
    {
        if (_character.Progress < 1f)
            return;
        if (FindWindow() is not { } window)
        {
            StartIdle();
            return;
        }

        // The jump peaks when the hands reach the edge, or at the limit if it is too high.
        _state = State.Leap;
        float needed = window.End.Y - _space.Floor - _character.HangReach;
        _leapRise = Mathf.Clamp(needed, 0f, _character.Height * MaxJumpHeight);
        _leapSeconds = Mathf.Max(MinLeapSeconds, Mathf.Sqrt(2f * _leapRise / Gravity));
        _timer = _leapSeconds;
        _character.Play(BodyAnimation.Leap, _leapSeconds);
    }

    private void UpdateLeap()
    {
        float remaining = Mathf.Max(_timer, 0f) / _leapSeconds;
        MoveTo(_character.Position.X, _space.Floor + _leapRise * (1f - remaining * remaining));
        if (_timer > 0f)
            return;

        _verticalSpeed = 0f;
        if (FindWindow() is { } window && IsAbove(window)
            && Mathf.Abs(window.End.Y - _character.Position.Y - _character.HandsHeight) <= CatchDistance)
        {
            _state = State.Hang;
            _seatOffset = _character.Position.X - window.Position.X;
            _settle = _character.Position.Y - (window.End.Y - _character.HandsHeight);
            _character.Play(BodyAnimation.Hang);
            return;
        }

        _missed = true;
        if (_windowId is not null)
            _givenUp[_windowId] = _time + GiveUpSeconds;
        StartFall();
    }

    private void UpdateHang()
    {
        if (!HoldOnTo(_character.HandsHeight) || _character.Progress < 1f)
            return;
        _state = State.Climb;
        _character.Play(BodyAnimation.Climb);
    }

    /// <summary>Climbs by moving the support from the hands to the feet.</summary>
    private void UpdateClimb()
    {
        float shift = Mathf.SmoothStep(0.3f, 0.8f, _character.Progress);
        if (HoldOnTo(Mathf.Lerp(_character.HandsHeight, _character.FeetHeight, shift)) && _character.Progress >= 1f)
            StartSit();
    }

    /// <summary>Jumps straight onto an edge that is too low to hang from.</summary>
    private void StartHop(Rect2 window)
    {
        _state = State.Hop;
        float rise = window.End.Y - _character.Position.Y + HopClearance;
        _verticalSpeed = Mathf.Sqrt(2f * Gravity * Mathf.Max(rise, HopClearance));
        _character.Face(0f);
        _character.Play(BodyAnimation.Fall);
    }

    private void UpdateHop(float delta)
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
        _character.Face(0f);
        _character.Play(BodyAnimation.SitDown);
        UpdateSit();
    }

    /// <summary>Keeps the character on the window edge and swings its feet from time to time.</summary>
    private void UpdateSit()
    {
        // The hips rest on the edge once seated; until then the feet stand on it.
        float seated = _character.HipsHeight - _character.Height * SeatThickness;
        float progress = Mathf.SmoothStep(0f, 1f, _swingingFeet ? 1f : _character.Progress);
        if (!HoldOnTo(Mathf.Lerp(_character.FeetHeight, seated, progress)))
            return;

        if (_timer <= 0f)
        {
            _swingingFeet = !_swingingFeet;
            _timer = _swingingFeet ? _character.DurationOf(BodyAnimation.SwingFeet) * GD.RandRange(2, 4) : NextSwingDelay();
            if (_swingingFeet)
                _character.Play(BodyAnimation.SwingFeet);
            else
                _character.HoldEnd(BodyAnimation.SitDown);
        }
    }

    /// <summary>
    /// Follows the window with a point of the body, given as its height, on the edge.
    /// Starts a fall and returns false if the window is gone.
    /// </summary>
    private bool HoldOnTo(float supportHeight)
    {
        if (FindWindow() is not { } window)
        {
            _verticalSpeed = 0f;
            StartFall();
            return false;
        }

        float x = window.Position.X + Mathf.Clamp(_seatOffset, 0f, window.Size.X);
        MoveTo(x, window.End.Y - supportHeight + _settle);
        return true;
    }

    private void StartFall()
    {
        _state = State.Fall;
        _windowId = null;
        _character.Face(0f);
        _character.Play(BodyAnimation.Fall);
    }

    private void UpdateFall(float delta)
    {
        ApplyGravity(delta);
        if (_character.Position.Y > _space.Floor)
            return;
        MoveTo(_character.Position.X, _space.Floor);
        if (_missed)
            StartFrustration();
        else
            StartIdle();
    }

    private void StartFrustration()
    {
        _state = State.Frustrated;
        _missed = false;
        _character.Play(BodyAnimation.Frustrated);
        _character.Express("sad", _character.DurationOf(BodyAnimation.Frustrated));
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

    /// <summary>Skips edges without room to sit, and high ones that were missed recently.</summary>
    private bool IsWorthTrying(string id, Rect2 window)
    {
        if (window.End.Y <= _space.Floor)
            return false;
        float reach = _character.HangReach + _character.Height * MaxJumpHeight;
        if (window.End.Y - _space.Floor <= reach + CatchDistance)
            return window.End.Y + _character.Height * SeatedHeadroom <= _space.Ceiling;
        return !_givenUp.TryGetValue(id, out float retryTime) || _time >= retryTime;
    }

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
