using Stacks_isaiah_brant;
using System;
using System.Collections.Generic;

namespace Stacks_isaiah_brant
{
    internal class Program
    {
        // Demonstrates stack operations with a deck of cards
        static void Main(string[] args)
        {
            // Create an array of Card objects to represent a deck
            Card[] myCardsArray = new Card[]
            {
                new Card("A", "Spades"),
                new Card("J","Clubs"),
                new Card("Q", "Diamonds"),
                new Card("Q", "Hearts"),
                new Card("10", "Hearts"),
                new Card("2", "Diamonds"),
                new Card("6", "Spades"),
                new Card("9", "Clubs"),
                new Card("A", "Diamonds")
            };
            // Initialize a stack with the array of cards
            Stack<Card> startingDeck = new Stack<Card>(myCardsArray);
            // Display the cards in the deck
            Console.WriteLine("Cards in Deck:");
            foreach (Card card in startingDeck)
            {
                Console.WriteLine($"The {card.Number} of {card.Suit}!");
            }
            // Show the count of cards in the stack
            Console.WriteLine($"Cards in the stack: {startingDeck.Count}");
            // Create a hand of cards
            List<Card> myHand = new List<Card>();
            myHand.Add(new Card("Jack", "Diamonds"));
            myHand.Add(new Card("8", "Hearts"));
            myHand.Add(new Card("3", "Diamonds"));
            // Simulate drawing a card from the deck
            Console.WriteLine("Got any 8's?");
            if (startingDeck.Count > 0)
            {
                myHand.Add(startingDeck.Pop());
            }
            // Show the count of cards in the stack after drawing
            Console.WriteLine($"Cards in the stack: {startingDeck.Count}");
            // Display the cards in hand
            startingDeck.Push(myHand[0]);
            myHand.RemoveAt(0);
            // Show the count of cards in the stack after returning a card
            Console.WriteLine("Cards in Deck:");
            foreach (Card card in startingDeck)
            {
                Console.WriteLine($"The {card.Number} of {card.Suit}!");
            }
        }
    }
}