using System;
using System.Collections.Generic;
using System.Text;

namespace Breakout
{

    class Brick
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Health { get; set; }
        public bool IsDestroyed { get; set; }

        public Brick(int x, int y, int health)
        {
            X = x;
            Y = y;
            Health = health;
            IsDestroyed = false;
        }

        public bool Hit()
        {
            if (IsDestroyed)
                return false;

            Health--;

            if (Health <= 0)
            {
                Health = 0;
                IsDestroyed = true;
                return true;
            }

            return false;
        }

        public int GetPoints()
        {
            return IsDestroyed ? 10 : 0;
        }
    }
}