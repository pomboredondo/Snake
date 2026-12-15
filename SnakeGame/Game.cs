using System;

namespace SnakeGame
{
    class Game
    {
        public TimeSpan CooldownDuration { get; set; }
        public DateTime NextMoveTime { get; set; }

        public int[,] Grid { get; set; }
        public Position Length { get; set; }
        public char Input { get; set; }

        public bool Esc { get; set; }

        public Snake Snake { get; set; }
        public bool Win { get; set; }
        public bool SnakeDied { get; set; }

        public Game(Position p)
        {
            Grid = new int[p.Y, p.X];
            Length = new Position(p.X - 1, p.Y - 1);

            CooldownDuration = TimeSpan.FromSeconds(0.5);
            NextMoveTime = DateTime.UtcNow + CooldownDuration;

            Esc = false;

            Win = false;
            SnakeDied = false;
            Snake = new Snake(this, new Position(3, 4));
            PlaceFruit(Position.GetRandomValidPosition(this));
        }

        public void UpdateSnake()
        {
            if (DateTime.UtcNow >= NextMoveTime && !SnakeDied && !Win)
            {
                CheckVictory();
                Snake.CheckFuturePositions();

                switch (Input)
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

                    case '~': // Esc
                        Esc = true;
                        break;

                    default:
                        Snake.Bodies[0].MoveTo(new Position(Snake.Bodies[0].Position.X + 1, Snake.Bodies[0].Position.Y)); // Right
                        break;
                }
                if (!SnakeDied)
                {
                    Snake.MoveBodies();
                }
                Snake.EatFruit();

                NextMoveTime = DateTime.UtcNow + CooldownDuration;
            }
        }

        public void CheckKeyboard()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

                if (keyInfo.Key == ConsoleKey.W || keyInfo.Key == ConsoleKey.UpArrow)
                {
                    Input = CantMoveTo() != 'W' ? 'W' : Input;
                }
                else if (keyInfo.Key == ConsoleKey.S || keyInfo.Key == ConsoleKey.DownArrow)
                {
                    Input = CantMoveTo() != 'S' ? 'S' : Input;
                }
                else if (keyInfo.Key == ConsoleKey.A || keyInfo.Key == ConsoleKey.LeftArrow)
                {
                    Input = CantMoveTo() != 'A' ? 'A' : Input;
                }
                else if (keyInfo.Key == ConsoleKey.D || keyInfo.Key == ConsoleKey.RightArrow)
                {
                    Input = CantMoveTo() != 'D' ? 'D' : Input;
                }
            }
        }

        public char CantMoveTo()
        {
            Position headPos = Snake.Bodies[0].Position;
            Position neckPos = Snake.Bodies[1].Position;

            if (neckPos.Y == headPos.Y - 1) // 
            {
                return 'W';
            }
            else if (neckPos.Y == headPos.Y + 1)
            {
                return 'S';
            }
            else if (neckPos.X == headPos.X - 1)
            {
                return 'A';
            }
            else // (neckPos.X == headPos.X + 1)
            {
                return 'D';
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

        public void KillSnake()
        {
            foreach (Body b in Snake.Bodies)
            {
                PlaceSnake(-2, b.Position);
            }

            SnakeDied = true;
            Screen.PrintGame(this);
        }

        public void Victory()
        {
            foreach (Body b in Snake.Bodies)
            {
                PlaceSnake(-3, b.Position);
            }

            Win = true;
            Screen.PrintGame(this);
        }

        public bool CheckVictory()
        {
            bool victory = true;
            foreach (int i in Grid)
            {
                if (i == 0)
                {
                    victory = false;
                }
            }

            if (victory)
            {
                Victory();
            }

            return victory;
        }

    }
}