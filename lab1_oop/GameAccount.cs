using System;
using System.Collections.Generic;

namespace GameRatingSystem
{
    public class GameAccount
    {
        public string UserName { get; }
        private readonly List<Game> _gameHistory = new List<Game>();
        private int _currentRating;

        public int CurrentRating
        {
            get => _currentRating;
            private set
            {
                if (value < 1)
                    _currentRating = 1;
                else
                    _currentRating = value;
            }
        }

        public int GamesCount => _gameHistory.Count;

        public GameAccount(string userName, int initialRating = 100)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Ім'я користувача не може бути порожнім.");

            if (initialRating < 1)
                throw new ArgumentOutOfRangeException(nameof(initialRating), "Початковий рейтинг не може бути менше 1.");

            UserName = userName;
            CurrentRating = initialRating;
        }

        public void WinGame(string opponentName, int rating)
        {
            var game = new Game(opponentName, GameResult.Win, rating);
            _gameHistory.Add(game);
            CurrentRating += rating;
        }

        public void LoseGame(string opponentName, int rating)
        {
            var game = new Game(opponentName, GameResult.Loss, rating);
            _gameHistory.Add(game);
            CurrentRating -= rating;
        }

        public void GetStats()
        {
            Console.WriteLine($"\nСтатистика гравця {UserName}, Рейтинг: {CurrentRating}, Зіграно ігор: {GamesCount}");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"{"ID Гри",-6} | {"Опонент",-15} | {"Результат",-10} | {"Рейтинг",-8}");
            Console.WriteLine("------------------------------------------------");

            if (_gameHistory.Count == 0)
                Console.WriteLine("0 ігор зіграно");
            else
                foreach (var game in _gameHistory)
                {
                    string status = game.Result == GameResult.Win ? "Перемога" : "Поразка";
                    Console.WriteLine($"{game.GameId,-6} | {game.OpponentName,-15} | {status,-10} | {game.RatingPoints,-8}");
                }
        }
    }
}