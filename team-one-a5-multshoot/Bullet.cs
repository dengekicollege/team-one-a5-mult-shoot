using System;
using System.Numerics;
using System.IO;

namespace MohawkGame2D;
public class Bullet
{
	public Vector2 position = Vector2.UnitX * 10000;

	Vector2 velocity = new Vector2(1,1);

	public float bulletRadius = 10;
	public void Setup(Vector2 position, Vector2 velocity)
	{
		this.position = position;

		//this.velocity = velocity;
	}

	public void UpdatePosition(Vector2 direction)
	{
		velocity = new Vector2(100,100) * direction * Time.DeltaTime;
		position += velocity;
	}

	public void Render()
	{ 
		Draw.LineColor = Color.Black;
		Draw.LineSize = bulletRadius / 2;
		Draw.FillColor = Color.White;
		Draw.Circle(position, bulletRadius);
	}
}
