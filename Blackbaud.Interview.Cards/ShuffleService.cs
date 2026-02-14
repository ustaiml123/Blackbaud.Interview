namespace Blackbaud.Interview.Cards;
public class ShuffleService : IShuffleService
{
    private readonly Random _random = new Random();

    public void Shuffle(List<Card> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }

    public List<List<Card>> Deal(List<Card> cards, int people)
    {
        var result = new List<List<Card>>();

        for (int p = 0; p < people; p++)
            result.Add(new List<Card>());

        for (int i = 0; i < cards.Count; i++)
            result[i % people].Add(cards[i]);

        return result;
    }
}
