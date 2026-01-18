using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Input;

namespace SnakeGameWPF
{
    class GameManager
    {
        public event Action<int> ScoreChanged;
        public event Action GameOver;

        private Snake snake;
        private Food food;
        private Obstacle obstacle;
        private Canvas canvas;
        private int score;
        private GameMode mode;
        private bool gameOverCalled = false;

        public GameManager(Canvas c, GameMode m, Action<int> scoreCb, Action gameOverCb)
        {
            canvas = c;
            mode = m;

            // Очищаем canvas перед созданием новых объектов
            canvas.Children.Clear();

            snake = new Snake(canvas);
            food = new Food(canvas);
            if (mode == GameMode.Hard)
                obstacle = new Obstacle(canvas);

            ScoreChanged += scoreCb;
            GameOver += gameOverCb;

            score = 0;
            OnScoreChanged(score);
        }

        public void Update()
        {
            if (gameOverCalled) return;

            snake.Move();

            if (snake.IsOutOfBounds(canvas) || snake.SelfCollision())
            {
                EndGame();
                return;
            }

            if (mode == GameMode.Hard && obstacle != null)
            {
                if (obstacle is ICollidable collidableObstacle &&
                    collidableObstacle.CheckCollision(snake.HeadPosition))
                {
                    EndGame();
                    return;
                }
            }

            if (food is ICollidable collidableFood &&
                collidableFood.CheckCollision(snake.HeadPosition))
            {
                snake.Grow();
                food.Respawn();
                score++;
                OnScoreChanged(score);
            }
        }

        private void EndGame()
        {
            if (gameOverCalled) return;

            gameOverCalled = true;
            SaveRecord();
            OnGameOver();
        }

        void SaveRecord()
        {
            try
            {
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(appPath, "Records.json");

                Dictionary<string, int> data;

                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    data = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
                }
                else
                {
                    data = new Dictionary<string, int>
                    {
                        ["Classic"] = 0,
                        ["Hard"] = 0
                    };
                }

                var key = mode.ToString();

                if (!data.ContainsKey(key))
                {
                    data[key] = 0;
                }

                if (score > data[key])
                {
                    data[key] = score;
                    File.WriteAllText(path,
                        JsonSerializer.Serialize(data,
                        new JsonSerializerOptions { WriteIndented = true }));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        protected virtual void OnScoreChanged(int newScore)
        {
            ScoreChanged?.Invoke(newScore);
        }

        protected virtual void OnGameOver()
        {
            GameOver?.Invoke();
        }

        public void ChangeDirection(Key k) => snake.ChangeDirection(k);
    }
}