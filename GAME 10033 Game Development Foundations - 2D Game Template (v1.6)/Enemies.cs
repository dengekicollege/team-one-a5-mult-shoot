using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal class Enemies
    {
        float size = 10;
        Vector2 position;
        Vector2 direction;
        Vector2 speed;
        Vector2 center;
        bool field = false;

        public void eSprite()
        {
            Draw.FillColor = Color.White;
            Draw.Circle(position, 10);
            
        }
        public void SetUp()
        {
            center = Window.Size / 2;
            speed = new Vector2(100, 100);
            position = Random.Vector2(new Vector2(Window.Width-100,Window.Height-100), new Vector2(Window.Width+100,Window.Height+100));
            while((Vector2.Distance(position,center) >= Window.Width/2) != true)
            {
                position = Random.Vector2(new Vector2(Window.Width - 100, Window.Height - 100), new Vector2(Window.Width + 100, Window.Height + 100));

            }
            Vector2 postocircle = center - position;
            direction = Vector2.Normalize(postocircle);
          
        }
        public void movment()
        {
            Vector2 velocity = speed*direction*Time.DeltaTime; ;
            position += velocity;
        }

        public bool hitBox(float rad, Vector2 point)
        {

            float circlesRadii = rad + size;
            bool ishitboxHit = Vector2.Distance(position, point) <= circlesRadii;
            if (ishitboxHit == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void boundary()
        {
            float playerLeftEdge = position.X-size;
            float playerRightEdge = position.X+size;
            float playerTopEdge = position.Y-size;
            float playerBottomEdge = position.Y+size;


            bool isLeftOfWindow = playerLeftEdge <= 0;             // left check
            bool isRightOfWindow = playerRightEdge >= Window.Width;  // right check
            bool isAboveWindow = playerTopEdge <= 0;             // top check
            bool isBelowWindow = playerBottomEdge >= Window.Height; // bottom check
            if(isLeftOfWindow == false && isRightOfWindow == false && isAboveWindow == false && isBelowWindow == false && field == false)
            {
                field = true;

            }
            else if (isLeftOfWindow == true && field == true || 
                isRightOfWindow == true && field == true || 
                isAboveWindow == true && field == true || 
                isBelowWindow == true && field == true)
            {
                position = center;

            }

            



        }


    }
}
