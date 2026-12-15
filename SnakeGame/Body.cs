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
            Game.RemoveSnake(Position);
            Position = FuturePosition;
            Game.PlaceSnake(ID, FuturePosition);

            Screen.PrintGame(Game);

        }

        public bool CheckValidPosition(Position p)
        {
            return p.Y >= 0 && p.Y <= Game.Length.Y && p.X >= 0 && p.X <= Game.Length.X;
        }
    }
}