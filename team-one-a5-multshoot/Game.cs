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
        Monsters Monsters = new Monsters();
        public void Setup()
        {
            Window.SetTitle("Tank Survivor Versus");
            Window.SetSize(1024, 1024);
            Monsters.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(200);
            Monsters.Update();
        }
    }

}
