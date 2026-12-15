using System;

namespace SnakeGame
{
    class Snake
    {
        public Game Game { get; set; }

        public List<Body> Bodies { get; set; }

        public Snake(Game game, Position p)
        {
            Game = game;

            Bodies = new List<Body>();

            for (int i = 0; i < 4; i++) // Start 4 Bodies
            {
                AddNewBody(new Position(p.X - Bodies.Count, p.Y));
            }
        }

        public void MoveBodies()
        {
            for (int i = 1; i < Bodies.Count; i++) // int i = 1; because we skip the head
            {
                Bodies[i].MoveToFuturePosition();
            }
        }

        public void CheckFuturePositions()
        {
            for (int i = Bodies.Count - 1; i >= 1; i--)
            {
                Bodies[i].FuturePosition = Bodies[i - 1].Position;
            }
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

        public void AddNewBody(Position p)
        {
            Bodies.Add(new Body(Game, Bodies.Count + 1, p));
            Game.PlaceSnake(Bodies.Count, new Position(p.X, p.Y));
        }

        public void EatFruit()
        {
            if (!CheckFruit())
            {
                AddNewBody(Bodies[Bodies.Count - 1].Position);
                Game.PlaceFruit(Position.GetRandomValidPosition(Game));
            }
        }
    }
}