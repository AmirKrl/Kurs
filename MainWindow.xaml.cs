using System.Collections.Generic;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace SnakeGameWPF
{
    public partial class MainWindow : Window
    {
        private GameManager game;
        private DispatcherTimer timer;
        private GameMode currentMode = GameMode.Classic;
        private bool isGameRunning = false;
        private const int GameSpeed = 150; // Фиксированная скорость

        public MainWindow()
        {
            InitializeComponent();
            GameCanvas.Width = 480;
            GameCanvas.Height = 480;

            // Инициализируем таймер ОДИН РАЗ
            timer = new DispatcherTimer();
            timer.Interval = System.TimeSpan.FromMilliseconds(GameSpeed);
            timer.Tick += GameTimer_Tick;

            LoadAndDisplayRecords();
        }

        void GameTimer_Tick(object sender, EventArgs e)
        {
            game?.Update();
        }

        void LoadAndDisplayRecords()
        {
            try
            {
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                var path = System.IO.Path.Combine(appPath, "Records.json");

                if (System.IO.File.Exists(path))
                {
                    var json = System.IO.File.ReadAllText(path);
                    var data = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, int>>(json);

                    if (data != null && data.ContainsKey("Classic") && data.ContainsKey("Hard"))
                    {
                        RecordText.Text = $"Рекорды: Классика - {data["Classic"]} | Сложно - {data["Hard"]}";
                    }
                }
            }
            catch
            {
                RecordText.Text = "Рекорды не загружены";
            }
        }

        void StartNewGame()
        {
            // Останавливаем старую игру
            if (isGameRunning)
            {
                StopGame();
                return;
            }

            // Создаем новую игру
            GameCanvas.Children.Clear();

            game = new GameManager(GameCanvas, currentMode, UpdateScore, ShowGameOver);

            isGameRunning = true;
            ScoreText.Text = "Счёт: 0";
            StartButton.Content = "Остановить игру";

            // Запускаем таймер
            timer.Start();
            Focus();
        }

        void StopGame()
        {
            // Останавливаем таймер
            timer.Stop();

            isGameRunning = false;
            StartButton.Content = "Начать игру";

            // Очищаем старую игру
            game = null;
        }

        void UpdateScore(int s) => ScoreText.Text = $"Счёт: {s}";

        void ShowGameOver()
        {
            StopGame();
            LoadAndDisplayRecords();

            MessageBox.Show($"Игра окончена! Ваш счёт: {ScoreText.Text.Replace("Счёт: ", "")}\n" +
                          "Нажмите 'Начать игру' для новой игры.",
                          "Game Over",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (isGameRunning && game != null)
            {
                game.ChangeDirection(e.Key);
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartNewGame();
        }

        private void Classic_Click(object sender, RoutedEventArgs e)
        {
            currentMode = GameMode.Classic;
            ModeText.Text = "Режим: Классика";
            if (!isGameRunning)
            {
                ScoreText.Text = "Счёт: 0";
            }
        }

        private void Hard_Click(object sender, RoutedEventArgs e)
        {
            currentMode = GameMode.Hard;
            ModeText.Text = "Режим: Сложно";
            if (!isGameRunning)
            {
                ScoreText.Text = "Счёт: 0";
            }
        }

        // При закрытии окна останавливаем таймер
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            timer.Stop();
        }
    }
}