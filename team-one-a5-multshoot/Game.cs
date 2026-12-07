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
        Texture2D Background = Graphics.LoadTexture("C:\\Users\\epicg\\source\\repos\\team-one-a5-mult-shoot11\\team-one-a5-multshoot\\assets\\graphics\\Background2.png");
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(1024,1024);
        
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.Black);
            Graphics.Draw(Background, 0,0);
        }
    }

}
