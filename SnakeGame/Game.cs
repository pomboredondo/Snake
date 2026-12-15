using System;
using System.Security.Cryptography;

namespace SnakeGame
{
    class Game
    {
        public TimeSpan CooldownDuration { get; set; }
        public DateTime NextMoveTime { get; set; }

        public int[,] Grid { get; set; }
        public Position Length { get; set; }
        public char Direction { get; set; }

        public Snake Snake { get; set; }
        public bool Win { get; set; }

        public Game(Position p)
        {
            Length = new Position(p.X - 1, p.Y - 1);
            Grid = new int[p.Y, p.X];
            Snake = new Snake(this, new Position(4, 4));

            Win = false;
            CooldownDuration = TimeSpan.FromSeconds(0.75);
            NextMoveTime = DateTime.UtcNow + CooldownDuration;
        }

        public void UpdateSnakePosition()
        {
            if (DateTime.UtcNow >= NextMoveTime && !Snake.Dead)
            {
                Snake.CheckFuturePositions();

                switch (Direction)
                {
                    case 'W':
                        Snake.Bodies[0].MoveTo(new Position(Snake.Bodies[0].Position.X, Snake.Bodies[0].Position.Y - 1));
                        break;

                    case 'S':
                        Snake.Bodies[0].MoveTo(new Position(Snake.Bodies[0].Position.X, Snake.Bodies[0].Position.Y + 1));
                        break;

                    case 'A':
                        Snake.Bodies[0].MoveTo(new Position(Snake.Bodies[0].Position.X - 1, Snake.Bodies[0].Position.Y));
                        break;

                    case 'D':
                        Snake.Bodies[0].MoveTo(new Position(Snake.Bodies[0].Position.X + 1, Snake.Bodies[0].Position.Y));
                        break;

                    default:
                        Snake.Bodies[0].MoveTo(new Position(Snake.Bodies[0].Position.X + 1, Snake.Bodies[0].Position.Y)); // Right
                        break;
                }
                if (!Snake.Dead)

                Snake.MoveBodies();

                NextMoveTime = DateTime.UtcNow + CooldownDuration;
            }
        }

        public void CheckWASD()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.W:
                        Direction = Direction != 'S' ? 'W' : Direction;
                        break;

                    case ConsoleKey.S:
                        Direction = Direction != 'W' ? 'S' : Direction;
                        break;

                    case ConsoleKey.A:
                        Direction = Direction != 'D' ? 'A' : Direction;
                        break;

                    case ConsoleKey.D:
                        Direction = Direction != 'A' ? 'D' : Direction;
                        break;
                }
            }
        }

        public void PlaceFruit(Position p)
        {
            Grid[p.Y, p.X] = -1;
        }

        public void PlaceSnake(int value, Position p)
        {
            Grid[p.Y, p.X] = value;
        }

        public void RemoveSnake(Position p)
        {
            Grid[p.Y, p.X] = 0;
        }
    }
}