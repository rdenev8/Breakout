using System;
using System.Collections.Generic;
using System.Text;

namespace Breakout
{

    class Ball
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int DirectionX { get; set; }
        public int DirectionY { get; set; }
        public bool IsAttached { get; set; }

        public Ball(int x, int y)
        {
            X = x;
            Y = y;
            DirectionX = 1;
            DirectionY = -1;
            IsAttached = true;
        }

        public void Move()
        {
            X += DirectionX;
            Y += DirectionY;
        }

        public void BounceHorizontal()
        {
            DirectionX = -DirectionX;
        }

        public void BounceVertical()
        {
            DirectionY = -DirectionY;
        }

        public void Reset(int x, int y)
        {
            X = x;
            Y = y;
            DirectionX = 1;
            DirectionY = -1;
            IsAttached = true;
        }
    }
}