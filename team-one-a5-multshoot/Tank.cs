using System;
using System.Numerics;



namespace MohawkGame2D;

public class Tank
{

    public void Setup()
    {

    }
    Texture2D redtank = Graphics.LoadTexture("../../../../assets/graphics/TankSprite.png");
    Texture2D bluetank = Graphics.LoadTexture("../../../../assets/graphics/TankSprite2.png");
    public void Update()
    {
        Graphics.Scale = 1;
        Graphics.Draw(redtank, 0, 0);
        Graphics.Scale = 1;
        Graphics.Draw(bluetank, 0, 0);
    }


}
