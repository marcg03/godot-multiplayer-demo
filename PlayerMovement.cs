using System;
using Godot;

public partial class PlayerMovement : Node2D
{
	[Export(PropertyHint.Range, "0,1000,1")]
	public float Velocity = 200.0f;

	Vector2? target;

	public override void _Ready()
	{
		target = null;
	}

	public override void _Process(double delta)
	{
		if (!IsMultiplayerAuthority())
			return;

		if (target is Vector2 t)
		{
			Position = Position.MoveToward(t, Velocity * (float)delta);
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("primary_action"))
		{
			target = GetGlobalMousePosition();
		}
		else if (@event.IsActionPressed("secondary_action"))
		{
			target = null;
		}
	}
}
