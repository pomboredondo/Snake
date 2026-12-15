using System;

namespace SnakeGame
{
    class Position
    {
        public int[] XY { get; set; }

        public int X { get; set; }
        public int Y { get; set; }

        public Position()
        {
        }

        public Position(int[] xy)
        {
            XY = xy;
            X = XY[0];
            Y = XY[1];
        }

        public Position(int x, int y)
        {
            XY = new int[2] { x, y };
            X = x;
            Y = y;
        }
    }
}