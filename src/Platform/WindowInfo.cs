using Godot;

namespace ChuloDesktopMate.Platform;

/// <summary>A visible floating window, in logical pixels relative to the overlay.</summary>
public sealed record WindowInfo(string Id, Rect2 Bounds);
