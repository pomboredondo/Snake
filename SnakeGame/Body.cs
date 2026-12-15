using System;

namespace SnakeGame
{
    class Body
    {
        public Game Game { get; set; }

        public int ID { get; set; }

        public Position LastValidCheckParent { get; set; }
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
            Game.RemoveSnake(Position);
            Game.PlaceSnake(ID, p);

            Position = p;

            Screen.PrintScreen(Game);
        }

        public void MoveTo()
        {
            if (CheckSmallerParent() == new Position())
            {
                Game.RemoveSnake(new Position(Position.X, Position.Y));
                Game.PlaceSnake(ID, LastValidCheckParent);

                Position.X = LastValidCheckParent.X;
                Position.Y = LastValidCheckParent.Y;

                Screen.PrintScreen(Game);
            }
        }

        public Position CheckSmallerParent()
        {
            Position r;

            int up = Game.Grid[Position.Y - 1, Position.X];
            int down = Game.Grid[Position.Y + 1, Position.X];
            int left = Game.Grid[Position.Y, Position.X - 1];
            int right = Game.Grid[Position.Y, Position.X + 1];

            if (up == ID - 1)
            {
                r = new Position(Position.Y - 1, Position.X);
                LastValidCheckParent = r;
            }
            else if (down == ID - 1)
            {
                r = new Position(Position.Y + 1, Position.X);
                LastValidCheckParent = r;
            }
            else if (left == ID - 1)
            {
                r = new Position(Position.Y, Position.X - 1);
                LastValidCheckParent = r;
            }
            else if (right == ID - 1)
            {
                r = new Position(Position.Y, Position.X + 1);
                LastValidCheckParent = r;
            }
            else
            {
                r = new Position();
            }

            return r;

        }

        public Position CheckBiggerParent()
        {
            Position r;

            int up = Game.Grid[Position.Y - 1, Position.X];
            int down = Game.Grid[Position.Y + 1, Position.X];
            int left = Game.Grid[Position.Y, Position.X - 1];
            int right = Game.Grid[Position.Y, Position.X + 1];

            if (up == ID + 1)
            {
                r = new Position(Position.Y - 1, Position.X);
                LastValidCheckParent = r;
            }
            else if (down == ID + 1)
            {
                r = new Position(Position.Y + 1, Position.X);
                LastValidCheckParent = r;
            }
            else if (left == ID + 1)
            {
                r = new Position(Position.Y, Position.X - 1);
                LastValidCheckParent = r;
            }
            else if (right == ID + 1)
            {
                r = new Position(Position.Y, Position.X + 1);
                LastValidCheckParent = r;
            }
            else
            {
                r = new Position();
            }

            return r;

        }
    }
}