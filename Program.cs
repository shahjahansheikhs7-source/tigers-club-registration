using System;
using System.Collections.Generic;
using System.Linq;

namespace TigersSoccerClub
{
    // CHANGE 2: prices kept in one lookup table instead of nested if statements
    static class PriceList
    {
        private static readonly Dictionary<string, (double Fee, double Jersey)> prices =
            new Dictionary<string, (double Fee, double Jersey)>
            {
                { "kids",    (150, 100) },
                { "adults",  (230, 120) },
                { "seniors", (180, 120) }   // WEEK 6 CHANGE 1: new seniors category
            };

        public static IEnumerable<string> Types => prices.Keys;

        public static double GetCost(string type, bool jersey)
        {
            var entry = prices[type];
            return jersey ? entry.Fee + entry.Jersey : entry.Fee;
        }
    }

    class Player
    {
        public string Name { get; private set; }
        public string Type { get; private set; }
        public bool Jersey { get; private set; }
        public double Cost { get; private set; }

        public Player(string name, string type, bool jersey)
        {
            Name = name;
            Type = type;
            Jersey = jersey;
            Cost = PriceList.GetCost(type, jersey);
        }
    }

    // CHANGE 1: a Registration class that owns its own list of players,
    // so every registration can have a different number of players (1-4).
    class Registration
    {
        public int Number { get; }
        public List<Player> Players { get; } = new List<Player>();
        public double Total => Players.Sum(p => p.Cost);

        public Registration(int number)
        {
            Number = number;
        }

        public void AddPlayer(Player player)
        {
            if (Players.Count >= 4)
                throw new InvalidOperationException("A registration can have at most 4 players.");
            Players.Add(player);
        }
    }

    // CHANGE 3: all keyboard input and validation in one helper class
    static class InputHelper
    {
        public static int GetNumber(string message, int low, int high)
        {
            int value;
            Console.Write(message + " ");
            while (!int.TryParse(Console.ReadLine(), out value) || value < low || value > high)
            {
                Console.Write($"  Invalid - enter a number from {low} to {high}: ");
            }
            return value;
        }

        public static string GetText(string message)
        {
            Console.Write(message + " ");
            string text = Console.ReadLine()?.Trim();
            while (string.IsNullOrEmpty(text))
            {
                Console.Write("  Name cannot be blank, try again: ");
                text = Console.ReadLine()?.Trim();
            }
            return text;
        }

        public static string GetOption(string message, IEnumerable<string> allowed)
        {
            Console.Write($"{message} ({string.Join("/", allowed)}): ");
            string answer = Console.ReadLine()?.Trim().ToLower();
            while (!allowed.Contains(answer))
            {
                Console.Write($"  Please type {string.Join(" or ", allowed)}: ");
                answer = Console.ReadLine()?.Trim().ToLower();
            }
            return answer;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== Welcome to Tigers Soccer Club ==========\n");
            int count = InputHelper.GetNumber("Enter the total number of registrations:", 1, 50);
            var registrations = new List<Registration>();

            for (int r = 1; r <= count; r++)
            {
                Console.WriteLine($"\n--- Registration {r} ---");
                var reg = new Registration(r);
                int size = InputHelper.GetNumber("Number of players in this registration:", 1, 4);
                for (int i = 1; i <= size; i++)
                {
                    string name = InputHelper.GetText($"Player {i} name:");
                    string type = InputHelper.GetOption("Registration type", PriceList.Types);
                    bool jersey = InputHelper.GetOption("Jersey required", new[] { "yes", "no" }) == "yes";
                    reg.AddPlayer(new Player(name, type, jersey));
                }
                registrations.Add(reg);
            }

            ShowSummary(registrations);
            Console.WriteLine("\nPress Enter to close.");
            Console.ReadLine();
        }

        // CHANGE 4: LINQ-based summary that checks ALL players
        static void ShowSummary(List<Registration> registrations)
        {
            var allPlayers = registrations.SelectMany(r => r.Players).ToList();

            Console.WriteLine("\n================ Summary of Registration ================");
            Console.WriteLine($"{"Reg",-5}{"Name",-18}{"Type",-10}{"Jersey",-8}{"Cost",10}");
            foreach (var reg in registrations)
                foreach (var p in reg.Players)
                    Console.WriteLine($"{reg.Number,-5}{p.Name,-18}{p.Type,-10}{(p.Jersey ? "Yes" : "No"),-8}{p.Cost,10:F2}");

            double highest = allPlayers.Max(p => p.Cost);
            double lowest = allPlayers.Min(p => p.Cost);
            var topNames = allPlayers.Where(p => p.Cost == highest).Select(p => p.Name);
            var lowNames = allPlayers.Where(p => p.Cost == lowest).Select(p => p.Name);

            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine($"Highest spending player(s): {string.Join(", ", topNames)} - ${highest:F2}");
            Console.WriteLine($"Lowest spending player(s):  {string.Join(", ", lowNames)} - ${lowest:F2}");
            Console.WriteLine($"Total collected by the club: ${registrations.Sum(r => r.Total):F2}");

            // WEEK 6 CHANGE 2: total for each registration
            Console.WriteLine("---------------------------------------------------------");
            foreach (var reg in registrations)
                Console.WriteLine($"Registration {reg.Number}: {reg.Players.Count} player(s), total ${reg.Total:F2}");
        }
    }
}