using System;
using System.Numerics;

namespace MohawkGame2D;

public class Monsters
{
    public Texture2D monsters = Graphics.LoadTexture("../../../../assets/graphics/dqsprites.png");
    public int[] currentSprite;


    public void ChooseRandomSprite()
    {

    }
    public void Setup()
    {

    }

    public void Update()
    {
        Graphics.Draw(monsters, 0, 0);
    }

}

