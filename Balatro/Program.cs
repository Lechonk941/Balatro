using Balatro;

Card mycard = new Card(Rank.ACE, Suit.HEARTS);
mycard.PrintCard();
Deck deck = new Deck();
Console.WriteLine(deck.AvailableCount);
Console.WriteLine(deck.DrawnCount);
deck.PrintDeck();
