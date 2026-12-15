using System;

namespace SnakeGame
{
    static class Screen
    {
        public static void PrintGame(Game game) // □ ▢ ■ ▪ ▫ ▣ ▤ ▥ ▦ ▧ // # , - 
        {
            Console.Clear();
            for (int i = 0; i < game.Length.Y; i++)
            {
                for (int j = 0; j < game.Length.X; j++)
                {
                    if (game.Grid[i, j] == 0) // Null
                    {
                        Console.Write("▢ ");
                    }
                    else if (game.Grid[i, j] == -1) // Fruit
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == -2) // Dead snake 
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == -3) // Winner snake
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                     else if (game.Grid[i, j] == 1) // Snake head
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.Write("▦ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] > 1) // Snake body
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Green;
                        //Console.Write(game.Grid[i, j] + " "); // Debug
                        Console.Write("▦ "); 
                        Console.ForegroundColor = aux;
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }


    }
}