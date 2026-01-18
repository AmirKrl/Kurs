using System.Windows;

namespace SnakeGameWPF
{
    public interface ICollidable
    {
        Point Position { get; }
        bool CheckCollision(Point otherPosition);
    }
}