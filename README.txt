Snap! Card Game Simulator
_____________________________
 
A C console application that simulates the classic card game "Snap!" between two computer players.
 
How to Run
 
Prerequisites
- .NET 4.7.2 or later
- Visual Studio 2019 or later
 
Running the Application
 
Option 1: Using Visual Studio
1. Create a console application in visual studio with "CardApp" name
2. Add all the class files to the project and Press F5 or click "Start" to run the application

 
Game Rules
 
1. **Setup**: The game uses N packs of standard 52-card decks, shuffled together
2. **Matching**: Cards can match by:
   - **Face Value**: Same rank (e.g., 7♠ and 7♦)
   - **Suit**: Same suit (e.g., 3♦ and 9♦)
   - **Both**: Exact same card (e.g., Q♥ and Q♥)
3. **Gameplay**: Cards are played one at a time from the top of the pile
4. **Snap**: When two consecutive cards match, a random player wins all cards in the current run
5. **Winning**: The player with the most cards at the end wins
 
Features
 
- **Interactive Setup**: Choose number of packs (1-10) and matching condition
- **Flexible Display**: Option to show each turn or just final results
- **Detailed Results**: View summary of won cards and final scores
- **Replay Option**: Play multiple games without restarting
- **Error Handling**: Robust input validation and error management
 
Code Structure
 
- `PlayingCard.cs`: Represents a playing card with suit and face value
- `CardPlayer.cs`: Represents a player and their won cards
- `GameLogic.cs`: Contains the main game logic and simulation
- `Program.cs`: Handles user interface and program flow
 
Technical Details
 
- **Shuffling**: Uses Fisher-Yates algorithm for fair card shuffling
- **Random Selection**: Uses System.Random for determining snap winners
- **Memory Management**: Efficient list operations for card management
- **Clean Architecture**: Separation of concerns between game logic and UI
 
Example Output