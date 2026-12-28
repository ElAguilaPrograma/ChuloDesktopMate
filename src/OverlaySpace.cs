using Godot;

namespace ChuloDesktopMate;

/// <summary>Converts overlay pixels to world units, with the world origin at the overlay center.</summary>
public sealed class OverlaySpace(Vector2 size, float pixelsPerUnit)
{
    /// <summary>World height of the bottom edge of the screen.</summary>
    public float Floor => -Height / 2f;

    /// <summary>World height of the top edge of the screen.</summary>
    public float Ceiling => Height / 2f;

    /// <summary>Overlay width in world units.</summary>
    public float Width => size.X / pixelsPerUnit;

    /// <summary>Overlay height in world units.</summary>
    public float Height => size.Y / pixelsPerUnit;

    /// <summary>Converts a point from overlay pixels to world units.</summary>
    public Vector2 ToWorld(Vector2 pixels)
    {
        Vector2 centered = (pixels - size / 2f) / pixelsPerUnit;
        return new Vector2(centered.X, -centered.Y);
    }
}
