using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGameWPF
{
    class Food : ICollidable
    {
        Rectangle rect;
        Canvas canvas;
        Random rnd = new();

        public Point Position => new(rect.Margin.Left, rect.Margin.Top);

        public Food(Canvas c)
        {
            canvas = c;
            rect = new Rectangle { Width = 20, Height = 20, Fill = Brushes.Red };
            canvas.Children.Add(rect);
            Respawn();
        }

        public bool CheckCollision(Point otherPosition)
        {
            return Position.X == otherPosition.X && Position.Y == otherPosition.Y;
        }

        public void Respawn()
        {
            int maxX = (int)(canvas.ActualWidth / 20) - 1;
            int maxY = (int)(canvas.ActualHeight / 20) - 1;

            rect.Margin = new Thickness(
                rnd.Next(0, maxX) * 20,
                rnd.Next(0, maxY) * 20,
                0, 0
            );
        }
    }
}