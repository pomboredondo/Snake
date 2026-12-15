using System;

namespace SnakeGame
{
    class Snake
    {
        public Game Game { get; set; }

        public List<Body> Bodies { get; set; } = new List<Body>();
        public int BodiesCount { get; set; } = 1;

        public bool Dead { get; set; }

        public Snake(Game game, Position p)
        {
            Game = game;
            Dead = false;

            for (int i = 0; i < 4; i++) // Start 4 Bodies
            {
                AddNewBodie(new Position(p.X - (BodiesCount - 1), p.Y));
            }
        }

        public void MoveBodies()
        {
            for (int i = 1; i < Bodies.Count; i++) // int i = 1; because we skip the head
            {
                Bodies[i].MoveBody();
            }
        }

        public void CheckFuturePositions()
        {
            for (int i = Bodies.Count - 1; i >= 1; i--)
            {
                Bodies[i].FuturePosition = Bodies[i - 1].Position;
            }
        }

        public void TheSnakeDied()
        {
            foreach (Body b in Bodies)
            {
                Game.PlaceSnake(-2, b.Position);
            }

            Dead = true;
            Screen.PrintGame(Game);
        }

        public bool CheckFruit()
        {
            foreach (int i in Game.Grid)
            {
                if (i == -1)
                    return true;
            }
            return false;
        }

        public void EatFruit()
        {
            if (!CheckFruit())
            {
                AddNewBodie(new Position(0, 0));
                Game.PlaceFruit(GetRandomPosition());
            }
        }

        public void AddNewBodie(Position p)
        {
            Bodies.Add(new Body(Game, BodiesCount, new Position(p.X, p.Y)));
            Game.PlaceSnake(BodiesCount, new Position(p.X, p.Y));
            BodiesCount++;
        }

        public Position GetRandomPosition()
        {
            bool repeat = true;
            while (repeat)
            {
                int x = Random.Shared.Next(0, Game.Length.X);
                int y = Random.Shared.Next(0, Game.Length.Y);
                if (Game.Grid[y, x] == 0)
                    return new Position(x, y);
            }
            return new Position();
        }
    }
}