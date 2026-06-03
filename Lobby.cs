using System;
using Godot;

public partial class Lobby : Node2D
{
	[Export]
	public PackedScene ArenaScene;

	private Button _hostBtn;
	private ConnectMenu _connectMenu;

	public override void _Ready()
	{
		_hostBtn = GetNode<Button>("MainMenu/Host");
		_connectMenu = GetNode<ConnectMenu>("MainMenu/ConnectMenu");
	}

	private void OnConnect(string ip)
	{
		_hostBtn.Disabled = _connectMenu.Disabled = true;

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
		_hostBtn.Disabled = _connectMenu.Disabled = false;

		GD.Print("Failed to connect");
		Multiplayer.MultiplayerPeer = null;
	}
}
