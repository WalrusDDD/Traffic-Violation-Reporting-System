using System;
using System.Collections.Generic;
using System.Linq;

namespace TrafficViolationReporting
{
    public static class BarangayList
    {
        private static readonly (string Name, string District)[] all =
        {
            ("Adlaon", "North"), ("Agsungot", "North"), ("Apas", "North"), ("Babag", "South"),
            ("Bacayan", "North"), ("Banilad", "North"), ("Basak Pardo", "South"), ("Basak San Nicolas", "South"),
            ("Binaliw", "North"), ("Bonbon", "South"), ("Budlaan", "North"), ("Buhisan", "South"),
            ("Bulacao", "South"), ("Buot", "South"), ("Busay", "North"), ("Calamba", "South"),
            ("Cambinocot", "North"), ("Capitol Site", "North"), ("Carreta", "North"), ("Cogon Pardo", "South"),
            ("Cogon Ramos", "North"), ("Day-as", "North"), ("Duljo Fatima", "South"), ("Ermita", "North"),
            ("Guadalupe", "South"), ("Guba", "North"), ("Hipodromo", "North"), ("Inayawan", "South"),
            ("Kalubihan", "North"), ("Kalunasan", "South"), ("Kamagayan", "North"), ("Kamputhaw", "North"),
            ("Kasambagan", "North"), ("Kinasang-an Pardo", "South"), ("Labangon", "South"), ("Lahug", "North"),
            ("Lorega San Miguel", "North"), ("Lusaran", "North"), ("Luz", "North"), ("Mabini", "North"),
            ("Mabolo", "North"), ("Malubog", "North"), ("Mambaling", "South"), ("Pahina Central", "North"),
            ("Pahina San Nicolas", "South"), ("Pamutan", "South"), ("Pari-an", "North"), ("Paril", "North"),
            ("Pasil", "South"), ("Pit-os", "North"), ("Poblacion Pardo", "South"), ("Pulangbato", "North"),
            ("Pung-ol Sibugay", "South"), ("Punta Princesa", "South"), ("Quiot Pardo", "South"), ("Sambag I", "North"),
            ("Sambag II", "North"), ("San Antonio", "North"), ("San Jose", "North"), ("San Nicolas Proper", "South"),
            ("San Roque", "North"), ("Santa Cruz", "North"), ("Santo Niño", "North"), ("Sapangdaku", "South"),
            ("Sawang Calero", "South"), ("Sinsin", "South"), ("Sirao", "North"), ("Suba", "South"),
            ("Sudlon I", "South"), ("Sudlon II", "South"), ("T. Padilla", "North"), ("Tabunan", "South"),
            ("Tagba-o", "South"), ("Talamban", "North"), ("Taptap", "North"), ("Tejero", "North"),
            ("Tinago", "North"), ("Tisa", "South"), ("To-ong", "South"), ("Zapatera", "North")
        };
        public static readonly IReadOnlyList<string> Names = all.Select(b => b.Name).ToList();

        public static int Count => all.Length;
        public static string DistrictOf(string name)
        {
            foreach (var b in all)
            {
                if (string.Equals(b.Name, name, StringComparison.OrdinalIgnoreCase)) return b.District;
            }
            return "Unknown";
        }
        public static string? Pick(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (type part of the name, L = list all, Enter = cancel): ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input == "") return null;

                List<string> matches;
                if (input.Equals("L", StringComparison.OrdinalIgnoreCase))
                    matches = Names.ToList();
                else
                    matches = Names.Where(n => n.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList();

                if (matches.Count == 0)
                {
                    Console.WriteLine("  No barangay matches that. Try again.");
                    continue;
                }
                if (matches.Count == 1)
                {
                    Console.WriteLine($"  Selected: {matches[0]}");
                    return matches[0];
                }
                for (int i = 0; i < matches.Count; i++)
                {
                    Console.Write($"  {i + 1,2}. {matches[i],-22}");
                    if ((i + 1) % 3 == 0 || i == matches.Count - 1) Console.WriteLine();
                }

                Console.Write("Enter the number (or press Enter to search again): ");
                string pick = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(pick, out int number) && number >= 1 && number <= matches.Count)
                {
                    return matches[number - 1];
                }
            }
        }
    }
}
