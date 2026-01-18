using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGameWPF
{
    class Obstacle : ICollidable
    {
        Rectangle[] obstacles = new Rectangle[5];
        Canvas canvas;

        public Point Position => obstacles.Length > 0 ?
            new Point(obstacles[0].Margin.Left, obstacles[0].Margin.Top) :
            new Point(0, 0);

        public Obstacle(Canvas c)
        {
            canvas = c;
            Random rnd = new();

            for (int i = 0; i < obstacles.Length; i++)
            {
                obstacles[i] = new Rectangle
                {
                    Width = 20,
                    Height = 20,
                    Fill = Brushes.Gray
                };

                int x, y;
                do
                {
                    x = rnd.Next(5, 19) * 20;
                    y = rnd.Next(5, 19) * 20;
                } while ((x >= 200 && x <= 280) && (y >= 200 && y <= 280));

                obstacles[i].Margin = new Thickness(x, y, 0, 0);
                canvas.Children.Add(obstacles[i]);
            }
        }

        public bool CheckCollision(Point otherPosition)
        {
            return Collides(otherPosition);
        }

        public bool Collides(Point position)
        {
            foreach (var obstacle in obstacles)
            {
                if (obstacle.Margin.Left == position.X &&
                    obstacle.Margin.Top == position.Y)
                    return true;
            }
            return false;
        }
    }
}