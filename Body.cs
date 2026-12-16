using System;

namespace SnakeGame
{
    class Body
    {
        public Game Game { get; set; }

        public CellType CellType { get; set; }
        
        public Position Position { get; set; }
        public Position FuturePosition { get; set; }

        public Body(Game game, CellType cellType, Position position)
        {
            Game = game;
            CellType = cellType;
            Position = position;
        }

        public void MoveTo(Position p)
        {
            if ((!Position.CheckValidPosition(p, Game) || Position.CheckBodyInPosition(p, Game)) && !Game.Win)
                Game.KillSnake();
            else
            {
                Game.RemoveCell(Position);
                Game.PlaceCell(p, CellType);

                Position = p;
            }
        }

        public void MoveToFuturePosition()
        {
            Game.RemoveCell(Position);
            Position = FuturePosition;
            Game.PlaceCell(FuturePosition, CellType);
        }
    }
}