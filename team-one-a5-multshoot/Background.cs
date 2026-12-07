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
       public Texture2D BG = Graphics.LoadTexture("C:\\Users\\epicg\\source\\repos\\team-one-a5-mult-shoot11\\team-one-a5-multshoot\\assets\\graphics\\Background2.png");
        public void Update()
        {
            
            Window.ClearBackground(Color.Green);
            Graphics.Scale = 1;
            Graphics.Draw(BG, 0, 0);
        }
    }
}