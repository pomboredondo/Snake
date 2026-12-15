using System;

namespace SnakeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            Screen.PrintKeyBindings();

            try
            {
                while (running == true)
                {
                    Game game = new Game(new Position(8, 8));

                    while (!game.SnakeDied || game.Win)
                    {
                        game.UpdateSnake();
                        game.CheckKeyboard();
                        if (game.Esc)
                        {
                            running = false;
                            break;
                        }
                    }

                    Screen.PrintEndScreen(game);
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