using System;
using Godot;

public partial class ConnectMenu : VBoxContainer
{
	[Export]
	public bool Disabled
	{
		get => _disabled;
		set
		{
			_disabled = value;
			_connectBtn.Disabled = value;
			_ipInput.Editable = !value;
		}
	}

	private bool _disabled;

	private Button _connectBtn;
	private LineEdit _ipInput;

	[Signal]
	public delegate void OnConnectEventHandler(string ip);

	public override void _Ready()
	{
		_ipInput = GetNode<LineEdit>("IpInput");

		_connectBtn = GetNode<Button>("ConnectBtn");
		_connectBtn.Pressed += OnConnectPressed;
	}

	private void OnConnectPressed()
	{
		EmitSignal(SignalName.OnConnect, _ipInput.Text);
	}
}
