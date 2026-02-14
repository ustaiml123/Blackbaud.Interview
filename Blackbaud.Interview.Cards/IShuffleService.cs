using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackbaud.Interview.Cards;
public interface IShuffleService
{
    void Shuffle(List<Card> cards);
    List<List<Card>> Deal(List<Card> cards, int people);
}
