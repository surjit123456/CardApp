using System.Collections.Generic;
 
namespace CardApp
{
    public class CardPlayer
    {
        public string Name { get; set; }
        public List<PlayingCard> WonCards { get; set; }
 
        public CardPlayer(string name)
        {
            Name = name;
            WonCards = new List<PlayingCard>();
        }
 
        public void AddCards(List<PlayingCard> cards)
        {
            WonCards.AddRange(cards);
        }
 
        public int GetScore()
        {
            return WonCards.Count;
        }
    }
}