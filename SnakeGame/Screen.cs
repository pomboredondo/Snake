using System;

namespace SnakeGame
{
    static class Screen
    {
        public static void PrintScreen(Game game) // □ ▢ ■ ▪ ▫ ▣ ▤ ▥ ▦ ▧ // # , - 
        {
            Console.Clear();
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (game.Grid[i, j] == 0) // Vazio
                    {
                        Console.Write("▢ ");
                    }
                    else if (game.Grid[i, j] == -1) // Fruta
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] == -2) // Snake morta
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("■ ");
                        Console.ForegroundColor = aux;
                    }
                    else if (game.Grid[i, j] > 0) // Snake
                    {
                        ConsoleColor aux = Console.ForegroundColor;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(game.Grid[i, j] + " ");
                        //Console.Write("▦ "); 
                        Console.ForegroundColor = aux;
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }


    }
}