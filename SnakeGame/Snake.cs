using System;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace SnakeGame
{
    class Snake
    {
        public Game Game { get; set; }

        public List<Body> Bodies { get; set; } = new List<Body>();
        public int BodiesCount { get; set; } = 1;

        public bool Dead { get; set; }

        public Snake(Game game, Position p)
        {
            Game = game;
            Dead = false;

            for (int i = 0; i < 4; i++) // Start 4 Bodies
            {
                AddNewBodie(new Position(p.X - (BodiesCount - 1), p.Y));
            }
        }

        public void MoveBodies()
        {
            for (int i = 1; i < Bodies.Count; i++) // int i = 1; because we skip the head
            {
                Bodies[i].MoveBody();
            }
        }

        public void CheckFuturePositions()
        {
            for (int i = Bodies.Count - 1; i >= 1; i--)
            {
                Bodies[i].FuturePosition = Bodies[i - 1].Position;
            }
        }

        public void TheSnakeDied()
        {
            foreach (Body b in Bodies)
            {
                Game.PlaceSnake(-2, b.Position);
            }

            Dead = true;
            Screen.PrintGame(Game);
        }

        public void Victory()
        {
            foreach (Body b in Bodies)
            {
                Game.PlaceSnake(-3, b.Position);
            }

            Game.Win = true;
            Screen.PrintGame(Game);
        }

        public bool CheckFruit()
        {
            foreach (int i in Game.Grid)
            {
                if (i == -1)
                    return true;
            }
            return false;
        }

        public void EatFruit()
        {
            if (!CheckFruit())
            {
                AddNewBodie(Bodies[BodiesCount - 2].Position);
                Game.PlaceFruit(GetRandomPosition());
            }
        }

        public void AddNewBodie(Position p)
        {
            Bodies.Add(new Body(Game, BodiesCount, p));
            Game.PlaceSnake(BodiesCount, new Position(p.X, p.Y));
            BodiesCount++;
        }

        public Position GetRandomPosition()
        {
            for (int i = 0; i < Game.Length.Y; i++)
            {
                for (int j = 0; j < Game.Length.X; j++)
                {
                    if (Game.Grid[i, j] == 0)
                        return new Position(i, j);
                }
            }
            Victory();
            return new Position();
        }

        public void CheckVictory()
        {
            bool victory = true;
            foreach (int i in Game.Grid)
            {
                if (i == 0)
                {
                    victory = false;
                }
            }
            
            if (victory)
            {
                Victory();
            }
        }
    }
}