using System;

namespace SnakeGame
{
    class Snake
    {
        public Game Game { get; set; }

        public List<Body> BodyParts { get; set; }

        public Snake(Game game, Position p)
        {
            Game = game;
            BodyParts = new List<Body>();

            AddNewHead(new Position(p.X, p.Y)); // Start 1 Head
            for (int i = 0; i < 3; i++)         // Start 3 Bodies
                AddNewBody(new Position(p.X - BodyParts.Count, p.Y));
        }

        public void MoveBodies()
        {
            for (int i = 1; i < BodyParts.Count; i++) // int i = 1; because we skip the head
            {
                BodyParts[i].MoveToFuturePosition();
            }
        }

        public void CheckFuturePositions()
        {
            for (int i = BodyParts.Count - 1; i >= 1; i--)
            {
                BodyParts[i].FuturePosition = BodyParts[i - 1].Position;
            }
        }

        public void AddNewHead(Position p)
        {
            BodyParts.Add(new Body(Game, BodyParts.Count + 1, CellType.Head, p));
            Game.PlaceSnake(CellType.Head, new Position(p.X, p.Y));
        }

        public void AddNewBody(Position p)
        {
            BodyParts.Add(new Body(Game, BodyParts.Count + 1, CellType.Body, p));
            Game.PlaceSnake(CellType.Body, new Position(p.X, p.Y));
        }
    }
}