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

        public static List<Position> FreePositions(Game game)
        {
            List<Position> freePositions = new List<Position>();

            for (int y = 0; y < game.Length.Y - 1; y++)
            {
                for (int x = 0; x < game.Length.Y - 1; x++)
                {
                    if (game.Grid[y, x] == CellType.Empty)
                    {
                        freePositions.Add(new Position(x, y));
                    }
                }
            }
            return freePositions;
        }

        public static Position? GetRandomValidPosition(Game game)
        {
            List<Position> freePositions = FreePositions(game);

            if (freePositions.Count != 0)
            {
                int randomNumber = Random.Shared.Next(freePositions.Count);
                return freePositions[randomNumber];
            }
            else
            {
                return null;
            }
        }
    }
}