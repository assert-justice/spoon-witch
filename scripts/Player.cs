using Godot;
using System;

public partial class Player : CharacterBody2D
{
	// Exports
	[Export] public float Speed = 100;
	// Child nodes
	AnimatedSprite2D sprite;
	AnimatedSprite2D weaponSprite;
	CollisionShape2D shape;
	// Internals
	string lastDir = "down";
	public override void _Ready()
	{
		base._Ready();
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		weaponSprite = GetNode<AnimatedSprite2D>("WeaponSprite");
		shape = GetNode<CollisionShape2D>("CollisionShape2D");
	}
	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		var velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down") * Speed;
		Velocity = velocity;
		MoveAndSlide();
		if (Velocity.LengthSquared() > 0)
		{
			// Calculate new last direction
			int dir = Mathf.RoundToInt(Velocity.Angle() / (Mathf.Pi * 0.5f));
			if (dir < 0) dir += 4;
			string[] dirs = ["right", "down", "left", "up"];
			lastDir = dirs[dir];
			if (lastDir == "right" || lastDir == "left")
			{
				sprite.FlipH = lastDir == "left";
				weaponSprite.FlipH = lastDir == "left";
				lastDir = "side";
			}
			sprite.Play("walk_" + lastDir);
		}
		else
		{
			sprite.Play("idle_" + lastDir);
		}
		if (Input.IsActionJustPressed("attack"))
		{
			weaponSprite.Play("attack_" + lastDir);
		}
		weaponSprite.Visible = weaponSprite.IsPlaying();
	}
}
