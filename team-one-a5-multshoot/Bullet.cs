using System;
using System.Numerics;
using System.IO;

namespace MohawkGame2D;

public class Bullet
{
	// keyboard vars
	KeyboardKey shoot;

	Player player;
	
    Vector2 playerPosition;

	//public Vector2 bulletVelocity = new Vector2(50, 50);

	public Vector2 bulletVelocity;

	Vector2 direction;

	public Vector2 bulletspawnpos = Vector2.UnitX * 10000;

	//set up shoot key, the player to go along with it, and its shoot velocity
    public void Setup(KeyboardKey shoot, Player player)
	{
		this.shoot = shoot;

		this.player = player;
    }

	public void UpdatePosition()
	{
		bulletspawnpos += bulletVelocity * Time.DeltaTime;
	}

	public void RenderBullet()
	{
		Draw.LineColor = Color.Black;
		Draw.LineSize = 5;
		Draw.FillColor = Color.Gray;
		Draw.Circle(bulletspawnpos, 10);
	}
	public void SetupVelocity(int velocity)
	{
		//this.playerPosition = player;

		this.bulletVelocity.X = velocity;

		this.bulletVelocity.Y = velocity;
	}
	public void Update()
	{
		//local vars for shooting direction

		playerPosition = player.playerPos;

		direction = player.aimDir;

		if (Input.IsKeyboardKeyPressed(shoot) == true)
		{
			//Vector2 vectorFromPlayerToTarget = playerPosition - direction;

			//float x = vectorFromPlayerToTarget.X;

			//float y = vectorFromPlayerToTarget.Y;

			float x = direction.X;

			float y = direction.Y;

			float angle = MathF.Atan2(y, x);
			//spread range of bullets in degrees
			float spreadRange = 50;
			//convert degrees to radians
			float spreadRangeRad = spreadRange / 360 * MathF.Tau;

			for(int i = 0; i < 3; i++)
			{
				float percent = i / 2f;
				float shootangle = angle - spreadRangeRad / 2 * spreadRangeRad * percent;
				Vector2 shootdir = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
				// function for new setup on each bullet in game class
				SetupVelocity(50);
			}


			
		}



		if(Input.IsKeyboardKeyDown(KeyboardKey.G) == true)
		{
			Console.WriteLine($"the player position is{playerPosition.X} and {playerPosition.Y}");
		}
	}
}
