using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGameWPF
{
    class Snake
    {
        private List<Rectangle> body = new();
        private Direction direction = Direction.Right;
        private Direction nextDirection = Direction.Right;
        private Canvas canvas;
        private Point lastTailPosition;

        public Point HeadPosition => new(body[0].Margin.Left, body[0].Margin.Top);

        private enum Direction { Up, Down, Left, Right }

        public Snake(Canvas c)
        {
            canvas = c;
            // Удаляем старые сегменты змейки если есть
            ClearOldSnakeSegments();

            AddSegment(100, 100);
            AddSegment(80, 100);
            AddSegment(60, 100);
        }

        private void ClearOldSnakeSegments()
        {
            // Удаляем все элементы змейки из canvas
            var toRemove = new List<UIElement>();
            foreach (UIElement element in canvas.Children)
            {
                if (element is Rectangle rect && (rect.Fill == Brushes.Green || rect.Fill == Brushes.DarkGreen))
                {
                    toRemove.Add(element);
                }
            }

            foreach (var element in toRemove)
            {
                canvas.Children.Remove(element);
            }
        }

        private void AddSegment(double x, double y)
        {
            var rect = new Rectangle
            {
                Width = 20,
                Height = 20,
                Fill = body.Count == 0 ? Brushes.DarkGreen : Brushes.Green
            };
            rect.Margin = new Thickness(x, y, 0, 0);
            body.Add(rect);
            canvas.Children.Add(rect);
        }

        public void Move()
        {
            direction = nextDirection;

            if (body.Count > 0)
            {
                lastTailPosition = new Point(
                    body[^1].Margin.Left,
                    body[^1].Margin.Top
                );
            }

            for (int i = body.Count - 1; i > 0; i--)
            {
                body[i].Margin = body[i - 1].Margin;
            }

            var head = body[0];
            double x = head.Margin.Left;
            double y = head.Margin.Top;

            switch (direction)
            {
                case Direction.Up: y -= 20; break;
                case Direction.Down: y += 20; break;
                case Direction.Left: x -= 20; break;
                case Direction.Right: x += 20; break;
            }

            head.Margin = new Thickness(x, y, 0, 0);
        }

        public void ChangeDirection(Key key)
        {
            Direction newDirection = direction;

            switch (key)
            {
                case Key.W: newDirection = Direction.Up; break;
                case Key.S: newDirection = Direction.Down; break;
                case Key.A: newDirection = Direction.Left; break;
                case Key.D: newDirection = Direction.Right; break;
                case Key.Up: newDirection = Direction.Up; break;
                case Key.Down: newDirection = Direction.Down; break;
                case Key.Left: newDirection = Direction.Left; break;
                case Key.Right: newDirection = Direction.Right; break;
            }

            if (!IsOppositeDirection(direction, newDirection))
            {
                nextDirection = newDirection;
            }
        }

        private bool IsOppositeDirection(Direction current, Direction newDir)
        {
            return (current == Direction.Up && newDir == Direction.Down) ||
                   (current == Direction.Down && newDir == Direction.Up) ||
                   (current == Direction.Left && newDir == Direction.Right) ||
                   (current == Direction.Right && newDir == Direction.Left);
        }

        public void Grow()
        {
            AddSegment(lastTailPosition.X, lastTailPosition.Y);
        }

        public bool IsOutOfBounds(Canvas c)
        {
            var head = body[0];
            return head.Margin.Left < 0 ||
                   head.Margin.Left >= c.ActualWidth ||
                   head.Margin.Top < 0 ||
                   head.Margin.Top >= c.ActualHeight;
        }

        public bool SelfCollision()
        {
            for (int i = 1; i < body.Count; i++)
            {
                if (HeadPosition == new Point(body[i].Margin.Left, body[i].Margin.Top))
                    return true;
            }
            return false;
        }
    }
}