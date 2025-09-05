using System;
namespace CardApp

{

    class Program

    {

        static void Main(string[] args)

        {

            Console.WriteLine("Welcome to the Snap! Card Game Simulator");

            Console.WriteLine(new string('=', 45));
 
            try

            {

                // Get number of packs

                int numberOfPacks = GetNumberOfPacks();
 
                // Get match condition

                GameLogic.MatchCondition matchCondition = GetMatchCondition();
 
                // Create and initialize game

                GameLogic game = new GameLogic();

                game.InitializeGame(numberOfPacks, matchCondition);
 
                // Ask if user wants to see turn-by-turn or just results

                bool showTurns = GetShowTurnsPreference();
 
                if (!showTurns)

                {

                    Console.WriteLine("Running simulation... (Turn-by-turn display disabled)");

                    // Temporarily redirect console output

                    var originalOut = Console.Out;

                    Console.SetOut(System.IO.TextWriter.Null);

                    game.PlayGame();

                    Console.SetOut(originalOut);
 
                    // Show only final results

                    game.DisplayFinalResults();

                }

                else

                {

                    game.PlayGame();

                }
 
                // Ask if user wants to see detailed card summary

                if (AskYesNo("\nWould you like to see a summary of won cards? (y/n): "))

                {

                    game.DisplayGameSummary();

                }
 
                // Ask if user wants to play again

                if (AskYesNo("\nWould you like to play another game? (y/n): "))

                {

                    Console.Clear();

                    Main(args); // Restart the game

                }

            }

            catch (Exception ex)

            {

                Console.WriteLine($"An error occurred: {ex.Message}");

            }
 
            Console.WriteLine("\nThank you for playing! Press any key to exit...");

            Console.ReadKey();

        }
 
        private static int GetNumberOfPacks()

        {

            while (true)

            {

                Console.Write("Enter the number of card packs to use (1-10): ");

                string input = Console.ReadLine();
 
                if (int.TryParse(input, out int packs) && packs >= 1 && packs <= 10)

                {

                    return packs;

                }
 
                Console.WriteLine("Please enter a valid number between 1 and 10.");

            }

        }
 
        private static GameLogic.MatchCondition GetMatchCondition()

        {

            while (true)

            {

                Console.WriteLine("\nSelect matching condition:");

                Console.WriteLine("1. Face Value (e.g., 7♠ matches 7♦)");

                Console.WriteLine("2. Suit (e.g., 3♦ matches 9♦)");

                Console.WriteLine("3. Both (e.g., Q♥ matches Q♥)");

                Console.Write("Enter your choice (1-3): ");
 
                string input = Console.ReadLine();
 
                switch (input)

                {

                    case "1":

                        return GameLogic.MatchCondition.FaceValue;

                    case "2":

                        return GameLogic.MatchCondition.Suit;

                    case "3":

                        return GameLogic.MatchCondition.Both;

                    default:

                        Console.WriteLine("Please enter 1, 2, or 3.");

                        break;

                }

            }

        }
 
        private static bool GetShowTurnsPreference()

        {

            return AskYesNo("\nWould you like to see each turn? (y/n - 'n' for faster simulation): ");

        }
 
        private static bool AskYesNo(string question)

        {

            while (true)

            {

                Console.Write(question);

                string input = Console.ReadLine()?.ToLower();
 
                if (input == "y" || input == "yes")

                    return true;

                if (input == "n" || input == "no")

                    return false;
 
                Console.WriteLine("Please enter 'y' for yes or 'n' for no.");

            }

        }

    }

}
 