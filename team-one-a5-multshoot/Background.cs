using System;
using System.Data;
using System.Numerics;

namespace MohawkGame2D
{

    public class Background
    {
        public void Setup()
        {
   
        }
       public Texture2D BG = Graphics.LoadTexture("../../../assets/graphics/Background2.png");
        public void Update()
        {
            Graphics.Rotation = 0;
            Window.ClearBackground(Color.Green);
            Graphics.Scale = 1;
            Graphics.Draw(BG, 0, 0);
        }
    }
}