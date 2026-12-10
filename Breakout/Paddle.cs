using System;
using System.Collections.Generic;
using System.Text;

namespace Breakout
{

    class Paddle
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int NormalWidth { get; set; }
        public int WideTimer { get; set; }

        public Paddle(int x, int y)
        {
            X = x;
            Y = y;
            Width = 5;
            NormalWidth = 5;
            WideTimer = 0;
        }

        public void MoveLeft()
        {
            if (X > 1)
                X--;
        }

        public void MoveRight(int fieldWidth)
        {
            if (X + Width < fieldWidth - 1)
                X++;
        }

        public void Expand()
        {
            Width = NormalWidth + 2;
            WideTimer = 30;
        }

        public void UpdateTimer()
        {
            if (WideTimer > 0)
            {
                WideTimer--;

                if (WideTimer == 0)
                    Width = NormalWidth;
            }
        }

        public void ResetWidth()
        {
            Width = NormalWidth;
            WideTimer = 0;
        }
    }
}