using System;
using System.Numerics;
using System.IO;

namespace MohawkGame2D;

public class Bullet
{
	// keyboard vars
	KeyboardKey shoot;

	Player player;

    Vector2 playerPosition = new Vector2();
    public void Setup(KeyboardKey shoot, Player player)
	{
		this.shoot = shoot;

		this.player = player;
    }

	public void Update()
	{
		playerPosition = player.playerPos;

		if(Input.IsKeyboardKeyDown(KeyboardKey.G) == true)
		{
			Console.WriteLine($"the player position is{playerPosition.X} and {playerPosition.Y}");
		}
	}
}
