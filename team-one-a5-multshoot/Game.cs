using System;
using System.Numerics;
using System.IO;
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
        Bullet[] player1bullet = new Bullet[3];
        Bullet[] player2bullet = new Bullet[3];
        Enemies[] enemys = new Enemies[100];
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

            //bullet setups

            for(int i = 0; i < player1bullet.Length; i++)
            {
                player1bullet[i] = new Bullet();
            }

            for(int i = 0; i < player2bullet.Length; i++)
            {
                player2bullet[i] = new Bullet();
            }

            player1.Setup(KeyboardKey.S, KeyboardKey.W, KeyboardKey.D, KeyboardKey.A, Color.Red, 341, Window.Height / 1.5f);

            player2.Setup(KeyboardKey.Down, KeyboardKey.Up, KeyboardKey.Right, KeyboardKey.Left, Color.Blue, 682, Window.Height / 1.5f);
            for (int i = 0; i < player1bullet.Length; i++)
            {
                player1bullet[i].Setup(KeyboardKey.Space, player1);
            }

            for (int i = 0; i < player2bullet.Length; i++)
            {
                player2bullet[i].Setup(KeyboardKey.Enter, player2);
            }
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        
        public void Update()
        {
            Window.ClearBackground(Color.Green);

            player1.Update();

            player2.Update();

            for (int i = 0; i < enemys.Length; i++)
            {
              
                enemys[i].life();

            }



            //update bullets
            for (int i = 0; i < player1bullet.Length; i++)
            {
                player1bullet[i].Update();
            }
            

            for (int i = 0; i < player2bullet.Length; i++)
            {
                player2bullet[i].Update();
            }
            // hard coded input for setup velocity every time shoot button is pressed
            //if (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == true)
            //{
            //    for(int i = 0; i < player1bullet.Length; i++)
            //    {
            //        player1bullet[i].SetupVelocity(player1.playerPos, 50);
            //    }
            //}
            // update pos and render bullets
            foreach (Bullet bullet in player1bullet)
            {
                bullet.UpdatePosition();
            }

            foreach (Bullet bullet in player1bullet)
            {
                bullet.RenderBullet();
            }

            foreach (Bullet bullet in player1bullet)
            {
                bullet.UpdatePosition();
            }
            foreach (Bullet bullet in player1bullet)
            {
                bullet.RenderBullet();
            }




        }
    }

}
