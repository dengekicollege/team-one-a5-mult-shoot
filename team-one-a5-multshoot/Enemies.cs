using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MohawkGame2D
{
    internal class Enemies
    {

        public bool exist = true;
        float size = 50;
        Vector2 position;
        Vector2 direction;
        Vector2 speed;
        Vector2 center;
        Vector2 velocity;
        bool field = false;
      
       
        Monsters sprites = new Monsters();




        //Sets spawn position, and sets the direction it moves in
        public void Spawn()
        {
            sprites.Setup();
            exist = true;
            field = false;
            center = Window.Size / 2;
            //speed = Random.Vector2(80, 120, 80, 120);
            speed = new Vector2(80, 80);
            position = Random.PointOnCircle()*Random.Integer(1100,1600) +center;
            
           
            Vector2 postocircle = center - position;
            direction = Vector2.Normalize(postocircle);
          
        }
        
        
        //Controls Enemy Existence 
        public void life()
        {
            if(exist == true)
            {
                movment();
                boundary();
                sprites.position = position- new Vector2 (50,50);
                sprites.Update();
                
               
            }
            else 
            {
                //if it dosn't exist makes sure that it is off screen
                position = new Vector2(-100, -100);
            }

        }
        //Controls how and where the enemy moves
        public void movment()
        {
            velocity = speed*direction*Time.DeltaTime; ;
            position += velocity;
        }

        //Checks if the values passed in overlaps with the hitbox of the enemy 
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

        //Checks if the enemy has left the boundary of the screen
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
            //Checks if the enemy has entered the field of play, if it has checks that
            if(isLeftOfWindow == false && isRightOfWindow == false && isAboveWindow == false && isBelowWindow == false && field == false)
            {
                field = true;

            }
            else if (isLeftOfWindow == true && field == true || 
                isRightOfWindow == true && field == true || 
                isAboveWindow == true && field == true || 
                isBelowWindow == true && field == true)
            {
                //If the enemy leaves the field after entering make it not exist
                exist = false;

            }

            



        }
        //makes it so that the enemies don't overlap on spawn 
        public void TryCollideWithOtherEnemies(Enemies[] enemys)
        {
            // if colliding
            //      change velocity

            foreach (Enemies other in enemys)
            {
                // Do not try to collide this enemy with itself
                if (this == other)
                    continue; // skip this element of the array

                // Minimum distance to not be colliding
                float sumRadii = this.size + other.size;
                // 
                Vector2 fromThisToOther = other.position - this.position;
                Vector2 direction = Vector2.Normalize(fromThisToOther);
                float distance = fromThisToOther.Length();

                // Do circle-circle collision check
                bool doOverlap = distance < sumRadii;
                if (doOverlap == true)
                {
                    // Move so they are not overlapping
                    
                    Vector2 displacement = direction*4;
                    // Move other away from this
                    other.position += displacement;
                    // Move this away from toher in opposite direction
                    this.position -= displacement;
                    
                    // change velocity
                    this.velocity = this.velocity.Length() * -direction;
                    other.velocity = other.velocity.Length() * +direction;
                }
            }
        }


    }
}
