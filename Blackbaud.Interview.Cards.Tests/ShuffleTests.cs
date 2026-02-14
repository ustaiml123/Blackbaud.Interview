using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Blackbaud.Interview.Cards.Tests;
public class ShuffleTests
{
    [Fact]
    public void Shuffle_ShouldNotChangeCardCount()
    {
        var deck = DeckGenerator.CreateDeck();
        var service = new ShuffleService();

        service.Shuffle(deck);

        Assert.Equal(52, deck.Count);
    }

    [Fact]
    public void Shuffle_ShouldKeepSameCards()
    {
        var original = DeckGenerator.CreateDeck();
        var deck = DeckGenerator.CreateDeck();

        var service = new ShuffleService();
        service.Shuffle(deck);

        Assert.True(original.All(deck.Contains));
    }
}
