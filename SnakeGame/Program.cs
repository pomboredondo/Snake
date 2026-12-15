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
                game.PlaceFruit(new Position(4, 2));

                while (!game.Dead)
                {
                    game.UpdateSnakePosition();
                    game.CheckWASD();
                }

                string message = game.Dead ? "YOU DIED" : "YOU WIN";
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