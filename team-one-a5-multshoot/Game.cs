using System;
using System.Numerics;
using System.IO;
using System.ComponentModel;
// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        Texture2D BG = Graphics.LoadTexture("C:\\Users\\epicg\\source\\repos\\team-one-a5-mult-shoot11\\team-one-a5-multshoot\\assets\\graphics\\Background2.png");
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>

        Player player1 = new Player();
        Player player2 = new Player();
        Enemies[] enemys = new Enemies[100];
        Bullet player1bullet = new Bullet();
        Bullet player2bullet = new Bullet();
        public void Setup()
        {
            Window.SetSize(1024, 1024);

            Window.SetTitle("Mult Shoot");

            player1.Setup(KeyboardKey.S, KeyboardKey.W, KeyboardKey.D, KeyboardKey.A, Color.Red, 341, Window.Height / 1.5f);

            for (int i = 0; i < enemys.Length; i++)
            {
                enemys[i]= new Enemies();
                enemys[i].Spawn();
            }
            for (int i = 0; i < enemys.Length; i++)
            {

                enemys[i].TryCollideWithOtherEnemies(enemys);

            }
            player1.Setup(KeyboardKey.S, KeyboardKey.W, KeyboardKey.D, KeyboardKey.A, Color.Red, 341, Window.Height / 1.5f);

            player2.Setup(KeyboardKey.Down, KeyboardKey.Up, KeyboardKey.Right, KeyboardKey.Left, Color.Blue, 682, Window.Height / 1.5f);
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Background BG = new Background();
            BG.Update();

            player1.Update();

            player2.Update();

            for (int i = 0; i < enemys.Length; i++)
            {
              
                enemys[i].life();

            }

            

            //shoot for player 1
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space))
            {
                Vector2 direction = player1.aimDir;

                float x = direction.X;

                float y = direction.Y;

                float angleFromPlayerToTarget = MathF.Atan2(y, x);

                //Vector2 shootdirection = new Vector2(MathF.Cos(), MathF.Sin());

                player1bullet.Setup(player1.playerPos, direction * 50);
            }

            player1bullet.UpdatePosition();
            //shoot for player 2
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Enter))
            {

            }

        }
    }

}
