using System;
using System.Numerics;
using System.IO;
using System.ComponentModel;
using GAME_10033_Game_Development_Foundations___2D_Game_Template__v1._6_;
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
        Enemies[] enemys = new Enemies[200];
        Bullet player1bullet = new Bullet();
        Bullet player2bullet = new Bullet();
        Background BG = new Background();

        ScoreFunctions scoreFunc = new ScoreFunctions();
        Vector2 direction1;
        Vector2 direction2;

        bool gameover = false;
        bool win1 = true;
        bool win2 = true;
        public void Setup()
        {
            Window.SetSize(1024, 1024);

            Window.SetTitle("Tank Survivor Versus");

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
            player2.red = true;
            player1.Setup(KeyboardKey.S, KeyboardKey.W, KeyboardKey.D, KeyboardKey.A, Color.Red, 341, Window.Height / 1.5f);

            player2.Setup(KeyboardKey.Down, KeyboardKey.Up, KeyboardKey.Right, KeyboardKey.Left, Color.Blue, 682, Window.Height / 1.5f);
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            if(gameover == true)
            {
                Window.ClearBackground(255);
                if (win1 == true)
                {
                    Text.Draw($"Player 1 Wins Score: {scoreFunc.player1Score}", 200, 200);
                }

                else if(win2 == true)
                {
                    Text.Draw($"Player 2 Wins Score: {scoreFunc.player2Score}", 200, 200);

                }


            }
            else
            {
                respawn();
                BG.Update();

               

                for (int i = 0; i < enemys.Length; i++)
                {

                    enemys[i].life();

                }

                Text.Draw($"Player 1: {scoreFunc.player1Score}", 0, 0);

                Text.Draw($"Player 2: {scoreFunc.player2Score}", 0, 30);


             

                //shoot for player 1
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Space) == true)
                {
                    direction1 = Vector2.Normalize(player1.aimDir - player1.playerPos);

                    float x = direction1.X;

                    float y = direction1.Y;

                    float angleFromPlayerToTarget = MathF.Atan2(y, x);

                    //Vector2 shootdirection = new Vector2(MathF.Cos(), MathF.Sin());

                    player1bullet.Setup(player1.aimDir, direction1 * 50);

                }


                player1bullet.UpdatePosition(direction1);
                player1bullet.Render();
                //shoot for player 2
                if (Input.IsKeyboardKeyPressed(KeyboardKey.Enter) == true)
                {
                    direction2 = Vector2.Normalize(player2.aimDir - player2.playerPos);

                    float x = direction2.X;

                    float y = direction2.Y;

                    float angleFromPlayerToTarget = MathF.Atan2(y, x);

                    //Vector2 shootdirection = new Vector2(MathF.Cos(), MathF.Sin());

                    player2bullet.Setup(player2.aimDir, direction2 * 50);
                }

                player2bullet.UpdatePosition(direction2);
                player2bullet.Render();

                //If playershoot eachother steal points
                if(player1.hitBox(player2bullet.bulletRadius, player2bullet.position) == true)
                {
                    scoreFunc.player1ScoreChangeByInt(-2);
                    scoreFunc.player2ScoreChangeByInt(2);


                }
                if (player2.hitBox(player1bullet.bulletRadius, player1bullet.position) == true)
                {
                    scoreFunc.player2ScoreChangeByInt(-2);
                    scoreFunc.player1ScoreChangeByInt(2);

                }



                for (int i = 0; i < enemys.Length; i++)
                {

                    if (enemys[i].hitBox(player1bullet.bulletRadius, player1bullet.position) == true)
                    {

                        enemys[i].exist = false;

                        scoreFunc.player1ScoreChangeByInt(1);
                    }
                    else if (enemys[i].hitBox(player2bullet.bulletRadius, player2bullet.position) == true)
                    {

                        enemys[i].exist = false;

                        scoreFunc.player2ScoreChangeByInt(1);
                    }

                    if (enemys[i].hitBox(50, player1.playerPos) == true)
                    {

                        enemys[i].exist = false;

                        scoreFunc.player1ScoreChangeByInt(-1);
                    }
                    else if (enemys[i].hitBox(50, player2.playerPos) == true)
                    {

                        enemys[i].exist = false;

                        scoreFunc.player2ScoreChangeByInt(-1);
                    }


                }
                if(scoreFunc.player1Score<0)
                {
                    gameover = true;
                    win1 = true;
                    
                }
                else if(scoreFunc.player2Score<0)
                {
                    gameover = true;
                    win2 = true;
                }

                player1.Update();

                player2.Update();

            }
           

        }


        //Respawn mechanics once all enemies are dead
        public void respawn()
        {
            int respawn = 0;

            //Collects if all enemies are dead
            for (int i = 0; i < enemys.Length; i++)
            {
                if (enemys[i].exist == false)
                {
                    respawn++;
                }

            }
            //respawns enemeis if there all dead
            if(respawn >= enemys.Length)
            {
                for (int i = 0; i < enemys.Length; i++)
                {
                    enemys[i].Spawn();
                }
                

            }
        }
    }

}
