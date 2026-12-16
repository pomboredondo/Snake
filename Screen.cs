using System;
using System.Diagnostics;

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
                    ConsoleColor foregroundColor = Console.ForegroundColor;
                    switch (game.Grid[i, j])
                    {
                        case CellType.Empty:
                            Console.Write("- ");
                            break;

                        case CellType.Body:
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;

                        case CellType.Head:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;

                        case CellType.Fruit:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;

                        case CellType.DeadSnake:
                            Console.ForegroundColor = ConsoleColor.White;
                            break;

                        case CellType.WinningSnake:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;

                        default:
                            Console.ForegroundColor = foregroundColor;
                            throw new GameException($"Unknown celltype in the grid {game.Grid[i, j]}");
                    }

                    if (game.Grid[i, j] != CellType.Empty)
                    {
                        Console.Write("# ");
                        Console.ForegroundColor = foregroundColor;
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}