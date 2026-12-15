using System;

namespace SnakeGame
{
    class Snake
    {
        public Game Game { get; set; }

        public int HeadX { get; set; }
        public int HeadY { get; set; }

        public List<Body> Bodies { get; set; } = new List<Body>();
        public int BodiesCount { get; set; } = 1;

        public Snake(Game game, Position p)
        {
            Game = game;

            for (int i = 0; i < 4; i++)
            {
                Bodies.Add(new Body(Game, BodiesCount, new Position(p.X - (BodiesCount - 1), p.Y)));
                Game.PlaceSnake(BodiesCount, new Position(p.X - (BodiesCount - 1), p.Y));
                BodiesCount++;
            }
        }

        public void EatFruit()
        {
        }
    }
}