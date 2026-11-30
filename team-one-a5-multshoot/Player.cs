using System;
using System.Numerics;
using System.IO;
using System.Runtime;

namespace MohawkGame2D
{

    public class Player
    {
        public Vector2 playerPos;



        // keyboard vars
        KeyboardKey down;
        KeyboardKey up;
        KeyboardKey right;
        KeyboardKey left;
        Color playerColor;

        // setup a new player with unique controls
        public void Setup(KeyboardKey down, KeyboardKey up, KeyboardKey right, KeyboardKey left, Color color)
        {

            playerPos.X = Window.Width / 3;

            playerPos.Y = Window.Height / 2;

            this.down = down;
            this.up = up;
            this.right = right;
            this.left = left;
            this.playerColor = color;
        }
        int playerSpeed;

        // array for aiming directions
        Vector2[] aim = new Vector2[8];
        Vector2 aimDir;
        public void Update()
        {
            playerSpeed = 100;
            Draw.FillColor = playerColor;
            Draw.SetLineColor(Color.Black);
            Draw.SetLineSize(10);
            Draw.Circle(playerPos, 50);
            Draw.SetLineColor(Color.Gray);
            Draw.SetLineSize(15);
            // Down Cannon = 0
            aim[0] = new Vector2 (playerPos.X, playerPos.Y + 70);
            // Up Cannon = 1
            aim[1] = new Vector2 (playerPos.X, playerPos.Y - 70);
            // Right Cannon = 2
            aim[2] = new Vector2 (playerPos.X + 70, playerPos.Y);
            // Left Cannon = 3
            aim[3] = new Vector2 (playerPos.X - 70, playerPos.Y);
            // Down-Right Cannon = 4
            aim[4] = new Vector2(playerPos.X + 70, playerPos.Y + 70);
            // Down-Left Cannon = 5
            aim[5] = new Vector2(playerPos.X - 70, playerPos.Y + 70);
            // Up-Right Cannon = 6
            aim[6] = new Vector2(playerPos.X + 70, playerPos.Y - 70);
            // Up-Left Cannon = 7
            aim[7] = new Vector2(playerPos.X - 70, playerPos.Y - 70);

            // movement checks
            if (Input.IsKeyboardKeyDown(down))
            {
                //Draw.Line(playerPos, aim[0]);
                playerPos.Y += playerSpeed * Time.DeltaTime;
                aimDir = aim[0];
                
            }
            else if (Input.IsKeyboardKeyDown(up))
            {
                //Draw.Line(playerPos, aim[1]);
                playerPos.Y -= playerSpeed * Time.DeltaTime;
                aimDir = aim[1];
                
            }
            else if (Input.IsKeyboardKeyDown(right))
            {
                //Draw.Line(playerPos, aim[2]);
                playerPos.X += playerSpeed * Time.DeltaTime;
                aimDir = aim[2];
                
            }
            else if (Input.IsKeyboardKeyDown(left))
            {
                //Draw.Line(playerPos, aim[3]);
                playerPos.X -= playerSpeed * Time.DeltaTime;
                aimDir = aim[3];
                
            }

            Draw.Line(playerPos, aimDir);

        }
    }

}
