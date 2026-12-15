using System;
using System.Runtime.CompilerServices;

namespace SnakeGame
{
    class Body
    {
        public Game Game { get; set; }

        public int ID { get; set; }

        public Position Position { get; set; }
        public Position FuturePosition { get; set; }

        public Body(Game game, int id, Position position)
        {
            Game = game;

            ID = id;
            Position = position;
            CheckSmallerParent();
        }

        public void MoveTo(Position p)
        {
            if (CheckValidPosition(p))
            {
                Game.RemoveSnake(Position);
                Game.PlaceSnake(ID, p);

                Position = p;
                Screen.PrintGame(Game);
            }
            else
            {
                Game.Snake.TheSnakeDied();
            }
        }

        public void MoveBody()
        {
            if (!CheckSmallerParent())
            {
                Game.RemoveSnake(Position);
                Position = FuturePosition;
                Game.PlaceSnake(ID, FuturePosition);

                CheckSmallerParent();
                Screen.PrintGame(Game);
            }
        }

        public bool CheckValidPosition(Position p)
        {
            return p.Y >= 0 && p.Y <= Game.Length.Y && p.X >= 0 && p.X <= Game.Length.X;
        }

        public bool CheckSmallerParent()
        {
            Position up = new Position(Position.Y - 1, Position.X);
            Position down = new Position(Position.Y + 1, Position.X);
            Position left = new Position(Position.Y, Position.X - 1);
            Position right = new Position(Position.Y, Position.X + 1);

            Dictionary<Position, int> directions = new Dictionary<Position, int>();

            directions[up] = CheckValidPosition(up) ? Game.Grid[up.Y, up.X] : -5;
            directions[down] = CheckValidPosition(down) ? Game.Grid[down.Y, down.X] : -5;
            directions[left] = CheckValidPosition(left) ? Game.Grid[left.Y, left.X] : -5;
            directions[right] = CheckValidPosition(right) ? Game.Grid[right.Y, right.X] : -5;

            foreach (var direction in directions)
            {
                if (direction.Value == ID - 1) // It could cause issues if the ID is zero or one.
                {
                    return true;
                }
            }
            return false;
        }
    }
}