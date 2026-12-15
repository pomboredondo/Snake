using System;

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
        }

        public void MoveTo(Position p)
        {
            if (!Position.CheckValidPosition(p, Game) || Position.CheckBodyInPosition(p, Game))
            {
                Game.KillSnake();
            }
            else // (Position.CheckValidPosition(p, Game))
            {
                Game.RemoveSnake(Position);
                Game.PlaceSnake(ID, p);

                Position = p;
                Screen.PrintGame(Game);
            }
            
        }

        public void MoveToFuturePosition()
        {
            Game.RemoveSnake(Position);
            Position = FuturePosition;
            Game.PlaceSnake(ID, FuturePosition);

            Screen.PrintGame(Game);
        }
    }
}