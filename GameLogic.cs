using System;
using System.Collections.Generic;
using System.Linq;
 
namespace CardApp
{
    public class GameLogic
    {
        public enum MatchCondition
        {
            FaceValue,
            Suit,
            Both
        }
 
        private List<PlayingCard> gamePile;
        private List<PlayingCard> currentRun;
        private CardPlayer player1;
        private CardPlayer player2;
        private Random random;
        private MatchCondition matchCondition;
 
        public GameLogic()
        {
            gamePile = new List<PlayingCard>();
            currentRun = new List<PlayingCard>();
            player1 = new CardPlayer("Player 1");
            player2 = new CardPlayer("Player 2");
            random = new Random();
        }
 
        public void InitializeGame(int numberOfPacks, MatchCondition condition)
        {
            matchCondition = condition;
            CreateAndShuffleDeck(numberOfPacks);
 
            Console.WriteLine($"Game initialized with {numberOfPacks} pack(s) of cards.");
            Console.WriteLine($"Total cards: {gamePile.Count}");
            Console.WriteLine($"Match condition: {condition}");
            Console.WriteLine(new string('-', 50));
        }
 
        private void CreateAndShuffleDeck(int numberOfPacks)
        {
            gamePile.Clear();
 
            // Create N packs of cards
            for (int pack = 0; pack < numberOfPacks; pack++)
            {
                foreach (PlayingCard.Suit suit in Enum.GetValues(typeof(PlayingCard.Suit)))
                {
                    foreach (PlayingCard.FaceValue value in Enum.GetValues(typeof(PlayingCard.FaceValue)))
                    {
                        gamePile.Add(new PlayingCard(suit, value));
                    }
                }
            }
 
            // Shuffle the deck using Fisher-Yates algorithm
            ShuffleDeck();
        }
 
        private void ShuffleDeck()
        {
            for (int i = gamePile.Count - 1; i > 0; i--)
            {
                int randomIndex = random.Next(i + 1);
                PlayingCard temp = gamePile[i];
                gamePile[i] = gamePile[randomIndex];
                gamePile[randomIndex] = temp;
            }
        }
 
        public void PlayGame()
        {
            Console.WriteLine("Starting the game...\n");
 
            int turnCount = 0;
 
            while (gamePile.Count > 0)
            {
                turnCount++;
                PlayingCard currentCard = gamePile[0];
                gamePile.RemoveAt(0);
                currentRun.Add(currentCard);
 
                Console.WriteLine($"Turn {turnCount}: {currentCard}");
 
                // Check for match if we have at least 2 cards in current run
                if (currentRun.Count >= 2)
                {
                    PlayingCard previousCard = currentRun[currentRun.Count - 2];
 
                    if (IsMatch(previousCard, currentCard))
                    {
                        Console.WriteLine($"SNAP! {previousCard} matches {currentCard}");
 
                        // Randomly select winner
                        CardPlayer winner = random.Next(2) == 0 ? player1 : player2;
                        winner.AddCards(new List<PlayingCard>(currentRun));
 
                        Console.WriteLine($"{winner.Name} wins {currentRun.Count} cards!");
                        Console.WriteLine($"Current scores - {player1.Name}: {player1.GetScore()}, {player2.Name}: {player2.GetScore()}");
                        Console.WriteLine();
 
                        // Clear current run
                        currentRun.Clear();
                    }
                }
            }
 
            // Game finished
            DisplayFinalResults();
        }
 
        private bool IsMatch(PlayingCard card1, PlayingCard card2)
        {
            switch (matchCondition)
            {
                case MatchCondition.FaceValue:
                    return card1.MatchesByFace(card2);
                case MatchCondition.Suit:
                    return card1.MatchesBySuit(card2);
                case MatchCondition.Both:
                    return card1.MatchesByBoth(card2);
                default:
                    return false;
            }
        }
 
        public void DisplayFinalResults()
        {
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("GAME OVER!");
            Console.WriteLine(new string('=', 50));
 
            if (currentRun.Count > 0)
            {
                Console.WriteLine($"{currentRun.Count} cards were discarded (no final match).");
            }
 
            Console.WriteLine($"\nFinal Scores:");
            Console.WriteLine($"{player1.Name}: {player1.GetScore()} cards");
            Console.WriteLine($"{player2.Name}: {player2.GetScore()} cards");
 
            if (player1.GetScore() > player2.GetScore())
            {
                Console.WriteLine($"\n🎉 {player1.Name} WINS! 🎉");
            }
            else if (player2.GetScore() > player1.GetScore())
            {
                Console.WriteLine($"\n🎉 {player2.Name} WINS! 🎉");
            }
            else
            {
                Console.WriteLine($"\n🤝 IT'S A DRAW! 🤝");
            }
        }
 
        public void DisplayGameSummary()
        {
            Console.WriteLine("\nDetailed Results:");
            Console.WriteLine($"{player1.Name} won cards: {string.Join(", ", player1.WonCards.Take(10))}" +
                             (player1.WonCards.Count > 10 ? "..." : ""));
            Console.WriteLine($"{player2.Name} won cards: {string.Join(", ", player2.WonCards.Take(10))}" +
                             (player2.WonCards.Count > 10 ? "..." : ""));
        }
    }
}