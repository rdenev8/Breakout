using System;
using System.Collections.Generic;
using System.Text;

namespace Breakout
{

    enum PowerUpType
    {
        Wide,
        ExtraLife
    }

    class PowerUp
    {
        public int X { get; set; }
        public int Y { get; set; }
        public PowerUpType Type { get; set; }
        public bool IsCollected { get; set; }

        public PowerUp(int x, int y, PowerUpType type)
        {
            X = x;
            Y = y;
            Type = type;
            IsCollected = false;
        }

        public void Fall()
        {
            Y++;
        }

        public bool CheckCollision(Paddle paddle)
        {
            return Y == paddle.Y &&
                   X >= paddle.X &&
                   X < paddle.X + paddle.Width;
        }

        public void Apply(Paddle paddle, Game game)
        {
            if (IsCollected)
                return;

            if (Type == PowerUpType.Wide)
                paddle.Expand();

            if (Type == PowerUpType.ExtraLife && game.Lives < 5)
                game.Lives++;

            IsCollected = true;
        }
    }
}