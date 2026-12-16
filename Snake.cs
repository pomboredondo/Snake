using System;

namespace SnakeGame
{
    class Snake
    {
        public Game Game { get; set; }

        public List<Body> BodyParts { get; set; }

        public int InitialSnakeLength { get; set; }

        public Snake(Game game, Position p, int initialSnakeLength)
        {
            Game = game;
            InitialSnakeLength = initialSnakeLength;
            BodyParts = new List<Body>();

            AddNewHead(new Position(p.X, p.Y));         // Start 1 Head
            for (int i = 0; i < InitialSnakeLength; i++)// Start N Bodies
                AddNewBody(new Position(p.X - BodyParts.Count, p.Y));
        }

        public void MoveBodies()
        {
            for (int i = 1; i < BodyParts.Count; i++) // int i = 1; because we skip the head
                BodyParts[i].MoveToFuturePosition();
        }

        public void CheckFuturePositions()
        {
            for (int i = BodyParts.Count - 1; i >= 1; i--)
                BodyParts[i].FuturePosition = BodyParts[i - 1].Position;
        }

        public void AddNewHead(Position p)
        {
            BodyParts.Add(new Body(Game, CellType.Head, p));
            Game.PlaceCell(p, CellType.Head);
        }

        public void AddNewBody(Position p)
        {
            BodyParts.Add(new Body(Game, CellType.Body, p));
            Game.PlaceCell(p, CellType.Body);
        }
    }
}