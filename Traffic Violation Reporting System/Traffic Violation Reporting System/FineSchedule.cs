using System;
using System.Collections.Generic;

namespace TrafficViolationReporting
{
    public static class FineSchedule
    {
        public const decimal DefaultFine = 500m;

        private static readonly Dictionary<string, decimal> fines = new Dictionary<string, decimal>
        {
            { "Speeding", 1000m },
            { "Reckless driving", 2000m },
            { "Running a red light", 1000m },
            { "Illegal parking", 500m },
            { "No helmet", 500m },
            { "Overloading", 1000m },
            { "Beating the traffic light", 500m },
            { "Other", 500m }
        };

        public static decimal GetFine(string violationType)
        {
            if (fines.TryGetValue(violationType, out decimal fine)) return fine;
            return DefaultFine;
        }

        public static void ShowTable()
        {
            Console.WriteLine($"  {ConsoleUI.Fit("Violation type", 32)}Fine (PHP)");
            Console.WriteLine("  " + new string('-', 46));
            foreach (string type in Reporter.ViolationTypes)
            {
                Console.WriteLine($"  {ConsoleUI.Fit(type, 32)}{GetFine(type):N2}");
            }
            Console.WriteLine();
            Console.WriteLine("  (Sample amounts for this simulation - not official rates.)");
        }
    }
}
