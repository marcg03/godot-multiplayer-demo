using System;
using Godot;

public partial class Arena : Node2D
{
	[Export]
	public PackedScene PlayerScene;

	MultiplayerSpawner _spawner;
	Node2D _players;

	public override void _Ready()
	{
		_spawner = GetTree().CurrentScene.GetNode<MultiplayerSpawner>("MultiplayerSpawner");
		_spawner.SpawnFunction = Callable.From<int, GodotObject>(CustomSpawn);

		_players = GetTree().CurrentScene.GetNode<Node2D>("Players");

		if (!Multiplayer.IsServer())
			return;

		Multiplayer.PeerConnected += SpawnPlayer;
		SpawnPlayer(1);
	}

	void SpawnPlayer(long id)
	{
		_spawner.Spawn((Variant)id);
	}

	Node CustomSpawn(int id)
	{
		var player = PlayerScene.Instantiate<Node2D>();
		player.SetMultiplayerAuthority(id);
		player.Name = id.ToString();
		return player;
	}
}
