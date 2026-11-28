using System;
using System.Text;

namespace GameRatingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            GameAccount player1 = new GameAccount("Василь", 120);
            GameAccount player2 = new GameAccount("Богдан", 100);

            Console.WriteLine("Симуляція ігор розпочалась\n");

            PlayMatch(player1, player2, 25);
            PlayMatch(player2, player1, 40);
            PlayMatch(player1, player2, 150);

            player1.GetStats();
            player2.GetStats();

            try
            {
                Console.WriteLine("\nСпроба провести гру з від'ємним рейтингом");
                player1.WinGame(player2.UserName, -10);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void PlayMatch(GameAccount winner, GameAccount loser, int ratingPoints)
        {
            winner.WinGame(loser.UserName, ratingPoints);
            loser.LoseGame(winner.UserName, ratingPoints);

            Console.WriteLine($"Матч завершено! {winner.UserName} переміг {loser.UserName} (ставка: {ratingPoints} очок).");
        }
    }
}