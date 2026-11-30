// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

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
        
        Enemies test = new Enemies();
        public void Setup()
        {
            Window.SetSize(400, 400);
            test.SetUp();
        
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(5);
            test.movment();
            test.eSprite();
            test.boundary();
            if(test.hitBox(10, new Vector2(200,200)) == true) 
            {
                Draw.SetFillColor(Color.Red);
                Draw.Circle(200,200, 10);
            }
            else
            {
                Draw.SetFillColor(Color.White);
                Draw.Circle(200, 200, 10);
            }
        }
    }

}
