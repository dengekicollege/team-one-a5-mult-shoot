using System;
using System.Numerics;



namespace MohawkGame2D;

public class Tank
{

    public void Setup()
    {

    }
    public Texture2D redtank = Graphics.LoadTexture("../../../assets/graphics/TankSprite.png");
    public Texture2D bluetank = Graphics.LoadTexture("../../../assets/graphics/TankSprite2.png");
    public Vector2 position;
   
    public void redtankP()
    {
        Graphics.Scale = 0.1f;
        Graphics.Draw(redtank, position);
    }
    public void bluetankP()
    {
        Graphics.Scale = 0.1f;
        Graphics.Draw(bluetank, position);
    }


}
