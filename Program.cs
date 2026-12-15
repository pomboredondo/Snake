using System;

namespace SnakeGame
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                bool running = true;

                Screen.PrintKeyBindings();
                while (running == true)
                {
                    Game game = new Game(8);

                    while (!game.SnakeDied && !game.Win && !game.Esc)
                    {
                        game.NewFrame();
                        game.CheckKeyboard();
                        if (game.Esc)
                            running = false;
                    }

                    Screen.PrintEndScreen(game);
                }
            }
            catch (GameException e)
            {
                Console.WriteLine("An error ocurred");
                Console.WriteLine(e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("An error ocurred");
                Console.WriteLine(e.Message);
            }
        }
    }
}