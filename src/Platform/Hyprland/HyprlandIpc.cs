using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ChuloDesktopMate.Platform.Hyprland;

/// <summary>Sends requests to the Hyprland control socket.</summary>
public sealed class HyprlandIpc
{
    private const int TimeoutMs = 1000;
    private readonly string _socketPath;

    public HyprlandIpc()
    {
        string runtime = RequireVariable("XDG_RUNTIME_DIR");
        string signature = RequireVariable("HYPRLAND_INSTANCE_SIGNATURE");
        _socketPath = Path.Combine(runtime, "hypr", signature, ".socket.sock");
    }

    /// <summary>Requests data as JSON.</summary>
    public JsonElement Query(string command)
    {
        using JsonDocument document = JsonDocument.Parse(Send("j/" + command));
        return document.RootElement.Clone();
    }

    /// <summary>Runs Lua code in the compositor and fails if it is rejected.</summary>
    public void Eval(string lua)
    {
        string reply = Send("eval " + lua).Trim();
        if (reply != "ok")
            throw new InvalidOperationException($"Hyprland rejected the request: {reply}");
    }

    private string Send(string request)
    {
        using var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified)
        {
            ReceiveTimeout = TimeoutMs,
            SendTimeout = TimeoutMs,
        };
        socket.Connect(new UnixDomainSocketEndPoint(_socketPath));
        socket.Send(Encoding.UTF8.GetBytes(request));
        using var reader = new StreamReader(new NetworkStream(socket), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string RequireVariable(string name) =>
        Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException($"{name} is not set; is Hyprland running?");
}
