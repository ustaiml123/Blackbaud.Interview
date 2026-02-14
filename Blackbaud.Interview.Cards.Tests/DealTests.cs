using Blackbaud.Interview.Cards;
using System.Linq;
using Xunit;

public class DealTests
{
    [Fact]
    public void Deal_ShouldDistributeAllCards()
    {
        var deck = DeckGenerator.CreateDeck();
        var service = new ShuffleService();

        var result = service.Deal(deck, 4);

        int total = result.Sum(p => p.Count);

        Assert.Equal(52, total);
    }

    [Fact]
    public void Deal_ShouldDistributeEvenly_For4Players()
    {
        var deck = DeckGenerator.CreateDeck();
        var service = new ShuffleService();

        var result = service.Deal(deck, 4);

        foreach (var player in result)
            Assert.Equal(13, player.Count);
    }

    [Fact]
    public void Deal_ShouldHandleUnevenPlayers()
    {
        var deck = DeckGenerator.CreateDeck();
        var service = new ShuffleService();

        var result = service.Deal(deck, 5);

        int max = result.Max(p => p.Count);
        int min = result.Min(p => p.Count);

        Assert.True(max - min <= 1);
    }

    [Fact]
    public void Deal_ShouldNotDuplicateCards()
    {
        var deck = DeckGenerator.CreateDeck();
        var service = new ShuffleService();

        var result = service.Deal(deck, 4);

        var allCards = result.SelectMany(x => x);

        Assert.Equal(52, allCards.Distinct().Count());
    }
}
