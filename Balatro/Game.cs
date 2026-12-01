using System;
using System.Collections.Generic;
using System.Text;

namespace Balatro
{
    class Game
    {
        private Deck MyDeck;
        public void StartGame()
        {
            MyDeck = new Deck();
            Console.WriteLine("Game started!");
            Console.WriteLine("Available cards: " + MyDeck.AvailableCount);
            Console.WriteLine("Drawn cards: " + MyDeck.DrawnCount);
            Console.WindowHeight = 40;
        }
    }
}

