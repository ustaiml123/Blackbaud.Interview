namespace Blackbaud.Interview.Cards;
public static class DeckGenerator
{
    public static List<Card> CreateDeck()
    {
        var deck = new List<Card>();

        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                deck.Add(new Card(rank, suit));
            }
        }

        return deck;
    }
}
