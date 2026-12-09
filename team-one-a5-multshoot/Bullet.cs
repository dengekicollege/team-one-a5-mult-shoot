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

	Vector2 direction;

	//set up shoot key and the player to go along with it
    public void Setup(KeyboardKey shoot, Player player)
	{
		this.shoot = shoot;

		this.player = player;
    }

	public void Update()
	{
		//local vars for shooting direction

		playerPosition = player.playerPos;

		direction = player.aimDir;

		if(Input.IsKeyboardKeyDown(KeyboardKey.G) == true)
		{
			Console.WriteLine($"the player position is{playerPosition.X} and {playerPosition.Y}");
		}
	}
}
