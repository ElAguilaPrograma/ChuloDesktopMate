using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace ChuloDesktopMate.Platform.Hyprland;

/// <summary>
/// Hyprland-specific access to windows, cursor, and overlay placement.
/// State is polled in the background because Hyprland has no event for window dragging.
/// </summary>
public sealed class HyprlandDesktop : IWindowProvider, IOverlayHost, IDisposable
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(16);
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(1);

    private readonly HyprlandIpc _ipc = new();
    private readonly CancellationTokenSource _cancellation = new();
    private readonly string _overlayClass;
    private readonly string _monitorName;
    private readonly Vector2 _origin;
    private volatile bool _interactive;
    private volatile State _state = new([], new Vector2(-1, -1));

    public Vector2I Size { get; }

    /// <summary>Targets the monitor that is focused at startup.</summary>
    public HyprlandDesktop(string overlayClass)
    {
        _overlayClass = overlayClass;
        JsonElement monitor = _ipc.Query("monitors").EnumerateArray()
            .First(m => m.GetProperty("focused").GetBoolean());
        _monitorName = monitor.GetProperty("name").GetString()!;
        _origin = new Vector2(monitor.GetProperty("x").GetInt32(), monitor.GetProperty("y").GetInt32());
        float scale = monitor.GetProperty("scale").GetSingle();
        var pixels = new Vector2(monitor.GetProperty("width").GetInt32(), monitor.GetProperty("height").GetInt32());
        // Odd transforms are 90 or 270 degree rotations.
        if (monitor.GetProperty("transform").GetInt32() % 2 == 1)
            pixels = new Vector2(pixels.Y, pixels.X);
        Size = (Vector2I)(pixels / scale).Round();
    }

    public void Attach()
    {
        // The rule lives only in the running compositor; the user's config is not modified.
        _ipc.Eval($$"""
            hl.window_rule({
                name = "{{_overlayClass}}_overlay",
                match = { class = "^{{_overlayClass}}$" },
                monitor = "{{_monitorName}}",
                float = true, pin = true,
                move = { 0, 0 }, size = { {{Size.X}}, {{Size.Y}} },
                no_initial_focus = true, no_focus = true, no_follow_mouse = true, no_anim = true, no_blur = true,
                no_shadow = true, border_size = 0, rounding = 0, no_dim = true,
                opacity = "1.0 override 1.0 override",
            })
            """);
        Task.Run(RunAsync);
    }

    public IReadOnlyList<WindowInfo> GetFloatingWindows() => _state.Windows;

    public void SetInteractive(bool interactive) => _interactive = interactive;

    public Vector2 GetCursorPosition() => _state.Cursor;

    public void Dispose() => _cancellation.Cancel();

    private async Task RunAsync()
    {
        string? overlayAddress = null;
        bool? appliedInteractive = null;
        while (!_cancellation.IsCancellationRequested)
        {
            TimeSpan delay = PollInterval;
            try
            {
                overlayAddress ??= TryPlaceOverlay();
                bool interactive = _interactive;
                if (overlayAddress is not null && appliedInteractive != interactive)
                {
                    ApplyInteractive(overlayAddress, interactive);
                    appliedInteractive = interactive;
                }
                _state = ReadState();
            }
            catch (Exception error)
            {
                GD.PushWarning($"Hyprland poll failed: {error.Message}");
                delay = RetryInterval;
            }
            await Task.Delay(delay);
        }
    }

    /// <summary>
    /// Fixes the overlay placement if its window opened before the rule was registered.
    /// Returns the window address, or null while the window does not exist yet.
    /// </summary>
    private string? TryPlaceOverlay()
    {
        JsonElement[] clients = _ipc.Query("clients").EnumerateArray().ToArray();
        JsonElement overlay = clients.FirstOrDefault(c => c.GetProperty("class").GetString() == _overlayClass);
        if (overlay.ValueKind == JsonValueKind.Undefined)
            return null;
        string address = overlay.GetProperty("address").GetString()!;
        if (overlay.GetProperty("pinned").GetBoolean())
            return address;

        string target = $"window = \"address:{address}\"";
        DispatchWindow($"float({{ action = \"enable\", {target} }})");
        DispatchWindow($"move({{ monitor = \"{_monitorName}\", follow = false, {target} }})");
        DispatchWindow($"resize({{ x = {Size.X}, y = {Size.Y}, {target} }})");
        DispatchWindow($"move({{ x = {(int)_origin.X}, y = {(int)_origin.Y}, {target} }})");
        DispatchWindow($"pin({{ action = \"enable\", {target} }})");

        JsonElement previous = clients.FirstOrDefault(c => c.GetProperty("focusHistoryID").GetInt32() == 1);
        if (overlay.GetProperty("focusHistoryID").GetInt32() == 0 && previous.ValueKind != JsonValueKind.Undefined)
            _ipc.Eval($"hl.dispatch(hl.dsp.focus({{ window = \"address:{previous.GetProperty("address").GetString()}\" }}))");
        return address;
    }

    /// <summary>
    /// Uses the no_focus property because Hyprland still sends clicks to a
    /// floating window whose input region is empty.
    /// </summary>
    private void ApplyInteractive(string address, bool interactive) =>
        DispatchWindow($"set_prop({{ prop = \"no_focus\", value = \"{(interactive ? 0 : 1)}\", window = \"address:{address}\" }})");

    private void DispatchWindow(string call) => _ipc.Eval($"hl.dispatch(hl.dsp.window.{call})");

    private State ReadState()
    {
        JsonElement cursor = _ipc.Query("cursorpos");
        JsonElement monitor = _ipc.Query("monitors").EnumerateArray()
            .First(m => m.GetProperty("name").GetString() == _monitorName);
        int monitorId = monitor.GetProperty("id").GetInt32();
        string?[] visibleWorkspaces =
        [
            monitor.GetProperty("activeWorkspace").GetProperty("name").GetString(),
            monitor.GetProperty("specialWorkspace").GetProperty("name").GetString(),
        ];

        List<WindowInfo> windows = _ipc.Query("clients").EnumerateArray()
            .Where(c => c.GetProperty("floating").GetBoolean()
                && c.GetProperty("mapped").GetBoolean()
                && !c.GetProperty("hidden").GetBoolean()
                && c.GetProperty("monitor").GetInt32() == monitorId
                && c.GetProperty("class").GetString() != _overlayClass
                && (c.GetProperty("pinned").GetBoolean()
                    || visibleWorkspaces.Contains(c.GetProperty("workspace").GetProperty("name").GetString())))
            .OrderBy(c => c.GetProperty("focusHistoryID").GetInt32())
            .Select(c => new WindowInfo(
                c.GetProperty("address").GetString()!,
                new Rect2(ReadVector(c.GetProperty("at")) - _origin, ReadVector(c.GetProperty("size")))))
            .ToList();

        var position = new Vector2(cursor.GetProperty("x").GetSingle(), cursor.GetProperty("y").GetSingle());
        return new State(windows, position - _origin);
    }

    private static Vector2 ReadVector(JsonElement pair) => new(pair[0].GetSingle(), pair[1].GetSingle());

    private sealed record State(IReadOnlyList<WindowInfo> Windows, Vector2 Cursor);
}
