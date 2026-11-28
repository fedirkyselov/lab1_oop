using System;

namespace GameRatingSystem
{
    public enum GameResult
    {
        Win,
        Loss
    }

    public class Game
    {
        private static int _nextID = 0;

        public int GameId { get; }
        public string OpponentName { get; }
        public GameResult Result { get; }
        public int RatingPoints { get; }

        public Game(string opponentName, GameResult result, int ratingPoints)
        {
            if (string.IsNullOrWhiteSpace(opponentName))
                throw new ArgumentException("Ім'я опонента не може бути порожнім.");

            if (ratingPoints < 0)
                throw new ArgumentOutOfRangeException(nameof(ratingPoints), "Рейтинг на який грають не може бути від'ємним.");

            GameId = ++_nextID;
            OpponentName = opponentName;
            Result = result;
            RatingPoints = ratingPoints;
        }
    }
}