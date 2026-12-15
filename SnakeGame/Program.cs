using System;

namespace SnakeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                bool update = true;

                Game game = new Game(new Position(8, 8));
                game.PlaceFruit(new Position(4, 2));

                while (update)
                {
                    game.UpdateSnakePosition();
                    game.CheckWASD();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("An error ocurred");
                Console.WriteLine(e.Message);
            }
        }
    }
}