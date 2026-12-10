using System;
using System.Numerics;

namespace MohawkGame2D;

public class Monsters
{
    public Texture2D monsters = Graphics.LoadTexture("../../../../assets/graphics/dqspritesheet256.png");
    public Vector2 position;
    public int randomSprite;
    
    //Size
    const int width = 256;
    const int height = 256;

    //public void ChooseRandomSprite()
    //{

    //}
    public void Setup()
    {
        randomSprite = Random.Integer(16);
    }

    public void Update()
    {
        Graphics.Rotation = 0;
        int subsetX = randomSprite * width;
        int subsetY = 0;
        Vector2 subsetOrigin = new Vector2(subsetX, subsetY);
        Vector2 subsetSize = new Vector2(width, height);
        Graphics.Scale = 0.5f;
        Graphics.DrawSubset(monsters, position, subsetOrigin, subsetSize);
    }

}

