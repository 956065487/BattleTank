using Godot;
using System;

public partial class TestNode : Node2D
{
	[Export]
	public float Speed { get; set; } = 150f;

	private Bullet _bullet;

	private Bullet _bullet2;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Brick brick = (Brick)GetNode("Wall");
		Brick brick2 = (Brick)GetNode("Stone");
		
		brick.ChangeType(Game.BrickType.Wall);
		brick2.ChangeType(Game.BrickType.Stone);
		
		_bullet = (Bullet)GetNode("Bullet");
		_bullet2 = (Bullet)GetNode("Bullet2");

		_bullet.Dir = Game.Dir.Right;
		_bullet2.Dir = Game.Dir.Right;

		_bullet.Power = Game.BulletPower.Super;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_bullet.Position += Vector2.Right * Speed * (float)delta;
		_bullet2.Position += Vector2.Right * Speed * (float)delta;
	}
}
