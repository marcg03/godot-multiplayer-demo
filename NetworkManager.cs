using Godot;

public partial class NetworkManager : Node
{
	public static NetworkManager Instance { get; private set; }

	public override void _Ready()
	{
		Instance = this;
		Multiplayer.PeerConnected += OnPeerConnected;
		Multiplayer.PeerDisconnected += OnPeerDisconnected;
	}

	public void StartServer()
	{
		var peer = new ENetMultiplayerPeer();
		peer.CreateServer(8080);
		Multiplayer.MultiplayerPeer = peer;
	}

	public void JoinServer(string ip)
	{
		var peer = new ENetMultiplayerPeer();
		peer.CreateClient(ip, 8080);
		Multiplayer.MultiplayerPeer = peer;
	}

	private void OnPeerConnected(long id)
	{
		GD.Print("Peer connected: ", id);
	}

	private void OnPeerDisconnected(long id)
	{
		GD.Print("Peer disconnected: ", id);
	}
}
