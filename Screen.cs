using System;

namespace SnakeGame
{
    static class Screen
    {
        public static void PrintKeyBindings()
        {
            Console.WriteLine("Key bindings:");
            Console.WriteLine("To move: [ W A S D ] or [ Arrows ]");
            Console.WriteLine("To quit: [ Esc ]");
            Console.WriteLine();
            Console.Write("Press any key to continue");
            Console.ReadKey(intercept: true);
        }

        public static void PrintEndScreen(Game game)
        {
            if (!game.Esc)
            {
                ConsoleColor baseConsoleColor = Console.ForegroundColor;
                if (game.Win)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("GAME OVER");
                    Console.WriteLine("YOU WIN");
                }
                else if (game.SnakeDied)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("GAME OVER");
                    Console.WriteLine("YOU DIED");
                }
                Console.ForegroundColor = baseConsoleColor;
                Console.WriteLine();
                Console.Write("Press any key to play again ");
                Console.ReadKey(intercept: true);
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Thanks for playing!");
            }
        }

        public static void PrintGame(Game game)
        {
            Console.Clear();
            for (int i = 0; i < game.Length.Y - 1; i++)
            {
                for (int j = 0; j < game.Length.X - 1; j++)
                {
                    if (game.Grid[i, j] == CellType.Empty)
                    {
                        Console.Write("▢ ");
                    }
                    else if (game.Grid[i, j] == CellType.Body)
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("▦ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == CellType.Head)
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.Write("▦ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == CellType.Fruit)
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == CellType.DeadSnake)
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == CellType.WinningSnake)
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else
                    {
                        throw new GameException($"Unknown celltype in the grid {game.Grid[i, j]}");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}