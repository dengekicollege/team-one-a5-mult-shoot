using MohawkGame2D;
using System;
using System.Collections.Generic;
using System.Text;

namespace GAME_10033_Game_Development_Foundations___2D_Game_Template__v1._6_
{
    internal class ScoreFunctions
    {

        public int player1Score = 0;

        public int player2Score = 0;
        public void Setup()
        {

        }

        public void Update()
        {

        }

        public void player1ScoreChangeByInt(int amount)
        {
            player1Score += amount;
        }

        public void player1ScoreChangeByPercentage(int amount)
        {
            player1Score += (int)(player1Score + (amount / player1Score * 100));
        }

        public void player2ScoreChangeByInt(int amount)
        {
            player2Score += amount;
        }

        public void player2ScoreChangeByPercentage(int amount)
        {
            player2Score += (int)(player2Score + (amount / player2Score * 100));
        }

    }
}
