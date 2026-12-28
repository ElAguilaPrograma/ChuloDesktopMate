using Godot;

namespace ChuloDesktopMate.Platform;

/// <summary>Places the overlay on the desktop and locates the cursor over it.</summary>
public interface IOverlayHost
{
    /// <summary>Size of the overlay in logical pixels.</summary>
    Vector2I Size { get; }

    /// <summary>Keeps the overlay above other windows, covering the monitor.</summary>
    void Attach();

    /// <summary>Chooses whether the overlay receives clicks or lets them through.</summary>
    void SetInteractive(bool interactive);

    /// <summary>Returns the cursor position relative to the overlay.</summary>
    Vector2 GetCursorPosition();
}
