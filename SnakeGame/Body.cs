using System;
using System.Runtime.CompilerServices;

namespace SnakeGame
{
    class Body
    {
        public Game Game { get; set; }

        public int ID { get; set; }

        public Position LastValidCheckSmallerParent { get; set; }
        public Position LastValidCheckBiggerParent { get; set; }
        public Position Position { get; set; }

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
                Screen.PrintScreen(Game);
            }
            else
            {
                foreach (Body b in Game.Snake.Bodies)
                {
                    Game.PlaceSnake(-2, b.Position);
                }
                Game.Dead = true;
                Screen.PrintScreen(Game);
            }
        }

        public void MoveTo()
        {
            if (CheckSmallerParent() == new Position())
            {
                Game.RemoveSnake(Position);
                Game.PlaceSnake(ID, LastValidCheckSmallerParent);

                Position = LastValidCheckSmallerParent;

                Screen.PrintScreen(Game);
            }
        }

        public bool CheckValidPosition(Position p)
        {
            return p.Y >= 0 && p.Y <= Game.Length.Y && p.X >= 0 && p.X <= Game.Length.X;
        }

        public Position CheckSmallerParent()
        {
            Position p = new Position();

            Position up = new Position(Position.Y - 1, Position.X);
            Position down = new Position(Position.Y + 1, Position.X);
            Position left = new Position(Position.Y, Position.X - 1);
            Position right = new Position(Position.Y, Position.X + 1);

            Dictionary<Position, int> directions = new Dictionary<Position, int>();

            directions[up] = CheckValidPosition(up) ? Game.Grid[up.Y, up.X] : -1; // UP
            directions[down] = CheckValidPosition(down) ? Game.Grid[down.Y, down.X] : -1; // DOWN
            directions[left] = CheckValidPosition(left) ? Game.Grid[left.Y, left.X] : -1; // LEFT
            directions[right] = CheckValidPosition(right) ? Game.Grid[right.Y, right.X] : -1; // RIGHT

            foreach (var direction in directions)
            {
                if (direction.Value == ID - 1) // It could cause issues if the ID is zero.
                {
                    p = direction.Key;
                    LastValidCheckSmallerParent = p;
                }
            }

            return p;
        }

        public Position CheckBiggerParent()
        {
            Position p = new Position();

            Position up = new Position(Position.Y - 1, Position.X);
            Position down = new Position(Position.Y + 1, Position.X);
            Position left = new Position(Position.Y, Position.X - 1);
            Position right = new Position(Position.Y, Position.X + 1);

            Dictionary<Position, int> directions = new Dictionary<Position, int>();

            directions[up] = CheckValidPosition(up) ? Game.Grid[up.Y, up.X] : -1; // UP
            directions[down] = CheckValidPosition(down) ? Game.Grid[down.Y, down.X] : -1; // DOWN
            directions[left] = CheckValidPosition(left) ? Game.Grid[left.Y, left.X] : -1; // LEFT
            directions[right] = CheckValidPosition(right) ? Game.Grid[right.Y, right.X] : -1; // RIGHT

            foreach (var direction in directions)
            {
                if (direction.Value == ID + 1) // It could cause issues if the ID is zero.
                {
                    p = direction.Key;
                    LastValidCheckSmallerParent = p;
                }
            }

            return p;
        }
    }
}