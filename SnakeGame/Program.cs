using System;

namespace SnakeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Game game = new Game(new Position(8, 8));

                Screen.PrintGame(game);

                while (!game.SnakeDied || game.Win)
                {
                    game.UpdateSnakePosition();
                    game.CheckWASD();
                }

                string message = game.Win ? "YOU WIN" : "YOU DIED";
                Console.WriteLine(message);
            }
            catch (Exception e)
            {
                Console.WriteLine("An error ocurred");
                Console.WriteLine(e.Message);
            }
        }
    }
}