using Balatro;
using System;
using System.Collections.Generic;
using System.Text;
namespace Balatro
{
    class Deck
    {
        private List<Card> cards;
        private List<Card> drawnCards;
        public Deck()
        {
            cards = new List<Card>();
            drawnCards = new List<Card>();
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    cards.Add(new Card(rank, suit));
                }
            }
        }
        public int AvailableCount
        {
            get { return cards.Count; }
        }
        public int DrawnCount
        {
            get { return drawnCards.Count; }
        }
        public void PrintDeck()
        {
            Console.WriteLine("Available Cards:");
            foreach (Card card in cards)
            {
                card.PrintCard();
            }
            Console.WriteLine("Drawn Cards:");
            foreach (Card card in drawnCards)
            {
                card.PrintCard();
            }
        }
    }
}
 