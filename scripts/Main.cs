using Godot;
using System;

public partial class Main : Node
{
	WorldGen worldGen;
	bool hasLaunched = false;
	public override void _Ready()
	{
		base._Ready();
		GenWorld();
	}
	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (!hasLaunched && Input.IsActionJustPressed("reload")) GenWorld();
		if (!hasLaunched && Input.IsActionJustPressed("launch")) Launch();
	}

	void GenWorld()
	{
		WorldSettings worldSettings = new();
		worldGen = new(worldSettings);
		GetNode<Map>("Map").SetWorld(worldGen);
	}
	void Launch()
	{
		hasLaunched = true;
		GetNode<Control>("Map").Visible = false;
		GetNode<Game>("Game").SetMap(worldGen);
	}
}
