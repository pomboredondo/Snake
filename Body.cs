using System;

namespace SnakeGame
{
    class Body
    {
        public Game Game { get; set; }

        public int ID { get; set; }
        public CellType CellType { get; set; }

        public Position Position { get; set; }
        public Position FuturePosition { get; set; }

        public Body(Game game, int id, CellType cellType, Position position)
        {
            Game = game;
            ID = id;
            CellType = cellType;
            Position = position;
        }

        public void MoveTo(Position p)
        {
            if ((!Position.CheckValidPosition(p, Game) || Position.CheckBodyInPosition(p, Game)) && !Game.Win)
            {
                Game.KillSnake();
            }
            else
            {
                Game.RemoveSnake(Position);
                Game.PlaceSnake(CellType, p);

                Position = p;
            }
        }

        public void MoveToFuturePosition()
        {
            Game.RemoveSnake(Position);
            Position = FuturePosition;
            Game.PlaceSnake(CellType, FuturePosition);
        }
    }
}