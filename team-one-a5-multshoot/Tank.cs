using System;
using System.Data;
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
    public int rotate;
    
    public void redtankP()
    {
        Graphics.Scale = 0.2f;
        Graphics.Rotation = rotate;
        Graphics.Draw(redtank, position, redtank.Size / 2);
        
    }
    public void bluetankP()
    {
        Graphics.Scale = 0.2f;
        Graphics.Rotation = rotate;
        Graphics.Draw(bluetank, position, bluetank.Size/2);
    }


}
