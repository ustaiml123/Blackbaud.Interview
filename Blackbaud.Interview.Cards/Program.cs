namespace Blackbaud.Interview.Cards;

public static class Program
{
    static void Main()
    {
        Console.Write("Enter number of shuffle times: ");
        int shuffleTimes = int.Parse(Console.ReadLine());

        Console.Write("Enter number of people: ");
        int people = int.Parse(Console.ReadLine());

        var deck = DeckGenerator.CreateDeck();

        var shuffleService = new ShuffleService();

        for (int i = 0; i < shuffleTimes; i++)
            shuffleService.Shuffle(deck);

        Console.WriteLine("\nFinal Shuffled Deck:");
        foreach (var card in deck)
            Console.WriteLine(card);

        var distributed = shuffleService.Deal(deck, people);

        Console.WriteLine("\nCard distribution:\n");
        for (int i = 0; i < distributed.Count; i++)
        {
            Console.WriteLine($"Person {i + 1}:");
            foreach (var card in distributed[i])
                Console.WriteLine($"  {card}");
            Console.WriteLine();
        }
    } 
}

