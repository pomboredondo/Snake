using System;

namespace SnakeGame
{
    class Game
    {
        public TimeSpan FrameCooldownDuration { get; set; }
        public DateTime NextFrameTime { get; set; }

        public CellType[,] Grid { get; set; }
        public Position Length { get; set; }

        public bool Esc { get; set; }

        public Input Input { get; set; }

        public Snake Snake { get; set; }
        public bool Win { get; set; }
        public bool SnakeDied { get; set; }

        public Game(int length)
        {
            length++;
            Grid = new CellType[length, length];
            Length = new Position(length, length);

            FrameCooldownDuration = TimeSpan.FromSeconds(0.5);
            NextFrameTime = DateTime.UtcNow + FrameCooldownDuration;

            Input = Input.Right;

            Esc = false;
            Win = false;
            SnakeDied = false;

            Snake = new Snake(this, new Position(length / 2, length / 2));
            PlaceFruit(Position.GetRandomValidPosition(this));
        }

        public void NewFrame()
        {
            if (DateTime.UtcNow >= NextFrameTime && !SnakeDied && !Win)
            {
                CheckVictory();

                AteTheFruit();
                Snake.CheckFuturePositions();

                ExecuteInput();

                if (!SnakeDied)
                    Snake.MoveBodies();

                Screen.PrintGame(this);
                NextFrameTime = DateTime.UtcNow + FrameCooldownDuration;
            }
        }

        public void CheckKeyboard()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

                if (keyInfo.Key == ConsoleKey.W || keyInfo.Key == ConsoleKey.UpArrow)
                    Input = CantMoveTo() != Input.Up ? Input.Up : Input;

                else if (keyInfo.Key == ConsoleKey.S || keyInfo.Key == ConsoleKey.DownArrow)
                    Input = CantMoveTo() != Input.Down ? Input.Down : Input;

                else if (keyInfo.Key == ConsoleKey.A || keyInfo.Key == ConsoleKey.LeftArrow)
                    Input = CantMoveTo() != Input.Left ? Input.Left : Input;

                else if (keyInfo.Key == ConsoleKey.D || keyInfo.Key == ConsoleKey.RightArrow)
                    Input = CantMoveTo() != Input.Right ? Input.Right : Input;

                else if (keyInfo.Key == ConsoleKey.Escape)
                    Input = Input.Esc;
            }
        }

        public void ExecuteInput()
        {
            switch (Input)
            {
                case Input.Up:
                    Snake.BodyParts[0].MoveTo(new Position(Snake.BodyParts[0].Position.X, Snake.BodyParts[0].Position.Y - 1));
                    break;

                case Input.Down:
                    Snake.BodyParts[0].MoveTo(new Position(Snake.BodyParts[0].Position.X, Snake.BodyParts[0].Position.Y + 1));
                    break;

                case Input.Left:
                    Snake.BodyParts[0].MoveTo(new Position(Snake.BodyParts[0].Position.X - 1, Snake.BodyParts[0].Position.Y));
                    break;

                case Input.Right:
                    Snake.BodyParts[0].MoveTo(new Position(Snake.BodyParts[0].Position.X + 1, Snake.BodyParts[0].Position.Y));
                    break;

                case Input.Esc:
                    Esc = true;
                    break;
            }
        }

        public bool HaveFruit()
        {
            foreach (CellType cellType in Grid)
            {
                if (cellType == CellType.Fruit)
                    return true;
            }
            return false;
        }

        public void AteTheFruit()
        {
            if (!HaveFruit() && !Win)
            {
                Position randomValidPosition = Position.GetRandomValidPosition(this);
                Snake.AddNewBody(Snake.BodyParts[Snake.BodyParts.Count - 1].Position);

                if (randomValidPosition == null)
                    Victory();

                else
                    PlaceFruit(randomValidPosition);
            }
        }

        public Input CantMoveTo()
        {
            Position headPos = Snake.BodyParts[0].Position;
            Position neckPos = Snake.BodyParts[1].Position;

            if (neckPos.Y < headPos.Y)
                return Input.Up;

            else if (neckPos.Y > headPos.Y)
                return Input.Down;

            else if (neckPos.X < headPos.X)
                return Input.Left;

            else if (neckPos.X > headPos.X)
                return Input.Right;

            else
                throw new GameException("Neck is at the same position as the head");
        }

        public void PlaceFruit(Position p)
        {
            Grid[p.Y, p.X] = CellType.Fruit;
        }

        public void PlaceSnake(CellType cellType, Position p)
        {
            Grid[p.Y, p.X] = cellType;
        }

        public void RemoveSnake(Position p)
        {
            Grid[p.Y, p.X] = CellType.Empty;
        }

        public void KillSnake()
        {
            foreach (Body b in Snake.BodyParts)
            {
                PlaceSnake(CellType.DeadSnake, b.Position);
            }

            SnakeDied = true;
            Screen.PrintGame(this);
        }

        public void Victory()
        {
            foreach (Body b in Snake.BodyParts)
            {
                b.CellType = CellType.WinningSnake;
            }

            Win = true;
            Screen.PrintGame(this);
        }

        public bool CheckVictory()
        {
            bool victory = true;
            foreach (CellType cellType in Grid)
            {
                if (cellType == CellType.Empty)
                    victory = false;
            }
            if (victory)
                Victory();

            return victory;
        }

    }
}