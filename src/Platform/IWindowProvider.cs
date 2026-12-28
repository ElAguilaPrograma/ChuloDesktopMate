using System.Collections.Generic;

namespace ChuloDesktopMate.Platform;

/// <summary>Gives access to the windows of the current desktop.</summary>
public interface IWindowProvider
{
    /// <summary>Returns the visible floating windows, most recently focused first.</summary>
    IReadOnlyList<WindowInfo> GetFloatingWindows();
}
