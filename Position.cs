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
            return p.Y >= 0 && p.Y < game.Length.Y - 1 && p.X >= 0 && p.X < game.Length.X - 1;
        }

        public static bool CheckBodyInPosition(Position p, Game game)
        {
            return game.Grid[p.Y, p.X] == CellType.Body || game.Grid[p.Y, p.X] == CellType.Head;
        }

        public static Position GetRandomValidPosition(Game game)
        {
            bool forever = true;
            while (forever)
            {
                int x = Random.Shared.Next(0, game.Length.X - 1);
                int y = Random.Shared.Next(0, game.Length.Y - 1);

                if (game.Grid[y, x] == CellType.Empty)
                {
                    return new Position(x, y);
                }
                else if (game.CheckVictory())
                {
                    break;
                }
            }
            throw new GameException("No valid position");
        }
    }
}