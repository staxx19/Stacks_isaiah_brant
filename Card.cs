using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stacks_isaiah_brant
{
    // Represents a playing card with a number and suit
    internal class Card
    {
        // Read-only properties for card number and suit
        public string Number { get; }
        // Read-only property for card suit
        public string Suit { get; }
        // Constructor to initialize a card with a number and suit
        public Card(string numParam, string suitParam)
        {
            Number = numParam;
            Suit = suitParam;
        }
    }
}