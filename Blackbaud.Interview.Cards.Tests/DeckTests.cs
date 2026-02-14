using System.Linq;
using Xunit;

namespace Blackbaud.Interview.Cards.Tests;
public class DeckTests
{
    [Fact]
    public void CreateDeck_ShouldReturn52Cards()
    {
        var deck = DeckGenerator.CreateDeck();

        Assert.Equal(52, deck.Count);
    }

    [Fact]
    public void CreateDeck_ShouldContainUniqueCards()
    {
        var deck = DeckGenerator.CreateDeck();

        var unique = deck
            .Select(c => c.ToString())
            .Distinct();

        Assert.Equal(52, unique.Count());
    }
}
