using System;
using Godot;

public partial class ConnectMenu : VBoxContainer
{
	private LineEdit _ipInput;

	[Signal]
	public delegate void OnConnectEventHandler(string ip);

	public override void _Ready()
	{
		_ipInput = GetNode<LineEdit>("IpInput");

		var connectBtn = GetNode<Button>("ConnectBtn");
		connectBtn.Pressed += OnConnectPressed;
	}

	private void OnConnectPressed()
	{
		EmitSignal(SignalName.OnConnect, _ipInput.Text);
	}
}
