using System;
 
namespace CardApp
{
    public class PlayingCard
    {
        public enum Suit
        {
            Hearts,
            Diamonds,
            Clubs,
            Spades
        }
 
        public enum FaceValue
        {
            Ace = 1,
            Two = 2,
            Three = 3,
            Four = 4,
            Five = 5,
            Six = 6,
            Seven = 7,
            Eight = 8,
            Nine = 9,
            Ten = 10,
            Jack = 11,
            Queen = 12,
            King = 13
        }
 
        public Suit CardSuit { get; set; }
        public FaceValue Value { get; set; }
 
        public PlayingCard(Suit suit, FaceValue value)
        {
            CardSuit = suit;
            Value = value;
        }
 
        public override string ToString()
        {
            return $"{Value} of {CardSuit}";
        }
 
        public bool MatchesByFace(PlayingCard other)
        {
            return this.Value == other.Value;
        }
 
        public bool MatchesBySuit(PlayingCard other)
        {
            return this.CardSuit == other.CardSuit;
        }
 
        public bool MatchesByBoth(PlayingCard other)
        {
            return this.Value == other.Value && this.CardSuit == other.CardSuit;
        }
    }
}