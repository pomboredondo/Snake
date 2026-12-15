using System;

namespace SnakeGame
{
    class GameException : ApplicationException
    {
        public GameException(string message) : base(message)
        {
        }
    }
}