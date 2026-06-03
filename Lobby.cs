using System;
using Godot;

public partial class Lobby : Node2D
{
    [Export]
    public PackedScene PlayerScene;

    [Export]
    public PackedScene ArenaScene;

    private void OnConnect(string ip)
    {
        var peer = new ENetMultiplayerPeer();

        Multiplayer.ConnectedToServer += OnConnectedToServer;
        Multiplayer.ConnectionFailed += OnConnectionFailed;

        peer.CreateClient(ip, 7777);
        Multiplayer.MultiplayerPeer = peer;
    }

    private void OnHost()
    {
        var peer = new ENetMultiplayerPeer();
        peer.CreateServer(7777);
        Multiplayer.MultiplayerPeer = peer;

        GetTree().ChangeSceneToPacked(ArenaScene);
    }

    void OnConnectedToServer()
    {
        GD.Print("Connected to served... changing scene");
        GetTree().ChangeSceneToPacked(ArenaScene);
    }

    void OnConnectionFailed()
    {
        GD.Print("Failed to connect");
        Multiplayer.MultiplayerPeer = null;
    }
}
