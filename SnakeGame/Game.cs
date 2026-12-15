using System;
using System.Security.Cryptography;

namespace SnakeGame
{
    class Game
    {
        public TimeSpan CooldownDuration { get; set; } = TimeSpan.FromSeconds(1.5);
        public DateTime NextMoveTime { get; set; } = DateTime.UtcNow;

        public int[,] Grid { get; set; }
        public Position Length { get; set; }
        public char Direction { get; set; }

        public Snake Snake { get; set; }

        public Game(Position p)
        {
            Length = new Position(p.X - 1, p.Y - 1);

            Grid = new int[p.Y, p.X];
            Snake = new Snake(this, new Position(4, 4));
        }

        public void UpdateSnakePosition()
        {
            if (DateTime.UtcNow >= NextMoveTime)
            {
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
                        Direction = 'W';
                        break;

                    case ConsoleKey.S:
                        Direction = 'S';
                        break;

                    case ConsoleKey.A:
                        Direction = 'A';
                        break;

                    case ConsoleKey.D:
                        Direction = 'D';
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