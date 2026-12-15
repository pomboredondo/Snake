using System;

namespace SnakeGame
{
    class Position
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Position()
        {
        }

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static bool CheckValidPosition(Position p, Game game)
        {
            return p.Y >= 0 && p.Y < game.Length.Y && p.X >= 0 && p.X < game.Length.X;
        }

        public static bool CheckBodyInPosition(Position p, Game game)
        {
            return game.Grid[p.Y, p.X] == CellType.Body;
        }

        public static Position GetRandomValidPosition(Game game)
        {
            bool forever = true;
            while (forever)
            {
                int x = Random.Shared.Next(0, game.Length.X);
                int y = Random.Shared.Next(0, game.Length.Y);

                if (game.Grid[y, x] == CellType.Empty)
                {
                    return new Position(x, y);
                }
                else if (game.CheckVictory())
                {
                    break;
                }
            }
            return new Position();
        }
    }
}