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
        
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>

        Player player1 = new Player();
        Player player2 = new Player();
        Enemies[] enemys = new Enemies[100];
        Bullet player1bullet = new Bullet();
        Bullet player2bullet = new Bullet();
        Background BG = new Background();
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
            
            BG.Update();

            player1.Update();

            player2.Update();

            for (int i = 0; i < enemys.Length; i++)
            {
              
                enemys[i].life();

            }



          


            //shoot for player 1
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == true)
            {
                Vector2 direction = player1.aimDir;

                float x = direction.X;

                float y = direction.Y;

                float angleFromPlayerToTarget = MathF.Atan2(y, x);

                //Vector2 shootdirection = new Vector2(MathF.Cos(), MathF.Sin());

                player1bullet.Setup(player1.aimDir, direction * 50);
                
            }
            
            
            player1bullet.UpdatePosition(Vector2.Normalize(player1.aimDir - player1.playerPos));
            player1bullet.Render();
            //shoot for player 2
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Enter) == true)
            {
                Vector2 direction = player2.aimDir;

                float x = direction.X;

                float y = direction.Y;

                float angleFromPlayerToTarget = MathF.Atan2(y, x);

                //Vector2 shootdirection = new Vector2(MathF.Cos(), MathF.Sin());

                player2bullet.Setup(player2.aimDir, direction * 50);
            }

            player2bullet.UpdatePosition(Vector2.Normalize(player2.aimDir - player2.playerPos));
            player2bullet.Render();

            for (int i = 0; i < enemys.Length; i++)
            {

                if (enemys[i].hitBox(player1bullet.bulletRadius, player1bullet.position) == true)
                {

                    enemys[i].exist = false;
                }
                else if (enemys[i].hitBox(player2bullet.bulletRadius, player2bullet.position) == true)
                {

                    enemys[i].exist = false;
                }


            }

        }
    }

}
