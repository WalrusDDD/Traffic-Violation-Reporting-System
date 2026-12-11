using System;
using System.Collections.Generic;
using System.Linq;

namespace TrafficViolationReporting
{
    public static class FinancialReport
    {
        public static void Show(AppData data)
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header("FINANCIAL REPORT - TRAFFIC FINES");
                Console.WriteLine("  1. Fines Summary (today / week / month / year / all time)");
                Console.WriteLine("  2. Fines by Violation Type");
                Console.WriteLine("  3. Fines by Barangay");
                Console.WriteLine("  4. Unpaid Fines (outstanding)");
                Console.WriteLine("  5. Collections by Officer");
                Console.WriteLine("  6. Fine Schedule");
                Console.WriteLine("  7. Back");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 7);

                List<Report> fined = data.Reports.GetAll().Where(r => r.FineAmount > 0).ToList();

                switch (choice)
                {
                    case 1: ShowSummary(fined); break;
                    case 2: ShowByViolationType(fined); break;
                    case 3: ShowByBarangay(fined); break;
                    case 4: ShowUnpaid(fined); break;
                    case 5: ShowByOfficer(fined); break;
                    case 6:
                        ConsoleUI.Header("FINE SCHEDULE");
                        FineSchedule.ShowTable();
                        ConsoleUI.Pause();
                        break;
                    case 7: running = false; break;
                }
            }
        }

        private static void ShowSummary(List<Report> fined)
        {
            ConsoleUI.Header("FINES SUMMARY");
            if (!HasFines(fined)) return;

            DateTime today = DateTime.Today;

            var periods = new List<(string Label, List<Report> Items)>
            {
                ("Today",       fined.Where(r => r.OccurredAt.Date == today).ToList()),
                ("Last 7 days", fined.Where(r => r.OccurredAt.Date >= today.AddDays(-6)).ToList()),
                ("This month",  fined.Where(r => r.OccurredAt.Year == today.Year && r.OccurredAt.Month == today.Month).ToList()),
                ("This year",   fined.Where(r => r.OccurredAt.Year == today.Year).ToList()),
                ("All time",    fined)
            };

            Console.WriteLine("  Grouped by the date of the violation:");
            Console.WriteLine();
            Console.WriteLine($"  {ConsoleUI.Fit("Period", 14)}{ConsoleUI.Fit("Fines", 8)}{ConsoleUI.Fit("Assessed", 15)}" +
                              $"{ConsoleUI.Fit("Collected", 15)}{ConsoleUI.Fit("Unpaid", 15)}Rate");
            Console.WriteLine("  " + new string('-', 70));

            foreach (var period in periods)
            {
                decimal assessed = period.Items.Sum(r => r.FineAmount);
                decimal collected = period.Items.Where(r => r.FinePaid).Sum(r => r.FineAmount);
                Console.WriteLine($"  {ConsoleUI.Fit(period.Label, 14)}{ConsoleUI.Fit(period.Items.Count.ToString(), 8)}" +
                                  $"{ConsoleUI.Fit(Money(assessed), 15)}{ConsoleUI.Fit(Money(collected), 15)}" +
                                  $"{ConsoleUI.Fit(Money(assessed - collected), 15)}{Rate(collected, assessed)}");
            }

            Console.WriteLine();
            Console.WriteLine("  Payments received (counted by the date they were paid):");
            decimal paidToday = PaidSince(fined, today);
            decimal paidWeek = PaidSince(fined, today.AddDays(-6));
            decimal paidMonth = PaidSince(fined, new DateTime(today.Year, today.Month, 1));
            Console.WriteLine($"    Today        : PHP {Money(paidToday)}");
            Console.WriteLine($"    Last 7 days  : PHP {Money(paidWeek)}");
            Console.WriteLine($"    This month   : PHP {Money(paidMonth)}");
            ConsoleUI.Pause();
        }

        private static void ShowByViolationType(List<Report> fined)
        {
            ConsoleUI.Header("FINES BY VIOLATION TYPE");
            if (!HasFines(fined)) return;

            var rows = fined.GroupBy(r => r.ViolationType)
                            .Select(g => new
                            {
                                Name = g.Key,
                                Count = g.Count(),
                                Assessed = g.Sum(r => r.FineAmount),
                                Collected = g.Where(r => r.FinePaid).Sum(r => r.FineAmount)
                            })
                            .OrderByDescending(x => x.Assessed).ThenBy(x => x.Name).ToList();

            Console.WriteLine($"  {ConsoleUI.Fit("Violation type", 28)}{ConsoleUI.Fit("Fines", 8)}{ConsoleUI.Fit("Assessed", 15)}" +
                              $"{ConsoleUI.Fit("Collected", 15)}Unpaid");
            Console.WriteLine("  " + new string('-', 76));
            foreach (var row in rows)
            {
                Console.WriteLine($"  {ConsoleUI.Fit(row.Name, 28)}{ConsoleUI.Fit(row.Count.ToString(), 8)}{ConsoleUI.Fit(Money(row.Assessed), 15)}" +
                                  $"{ConsoleUI.Fit(Money(row.Collected), 15)}{Money(row.Assessed - row.Collected)}");
            }
            PrintTotalLine(fined, 28);
            ConsoleUI.Pause();
        }

        private static void ShowByBarangay(List<Report> fined)
        {
            ConsoleUI.Header("FINES BY BARANGAY");
            if (!HasFines(fined)) return;

            var rows = fined.GroupBy(r => r.Barangay)
                            .Select(g => new
                            {
                                Name = g.Key,
                                Count = g.Count(),
                                Assessed = g.Sum(r => r.FineAmount),
                                Collected = g.Where(r => r.FinePaid).Sum(r => r.FineAmount)
                            })
                            .OrderByDescending(x => x.Assessed).ThenBy(x => x.Name).ToList();

            List<string> lines = new List<string>();
            lines.Add($"  {ConsoleUI.Fit("Barangay", 22)}{ConsoleUI.Fit("District", 10)}{ConsoleUI.Fit("Fines", 7)}" +
                      $"{ConsoleUI.Fit("Assessed", 14)}{ConsoleUI.Fit("Collected", 14)}Unpaid");
            lines.Add("  " + new string('-', 78));
            foreach (var row in rows)
            {
                lines.Add($"  {ConsoleUI.Fit(row.Name, 22)}{ConsoleUI.Fit(BarangayList.DistrictOf(row.Name), 10)}" +
                          $"{ConsoleUI.Fit(row.Count.ToString(), 7)}{ConsoleUI.Fit(Money(row.Assessed), 14)}" +
                          $"{ConsoleUI.Fit(Money(row.Collected), 14)}{Money(row.Assessed - row.Collected)}");
            }
            ConsoleUI.PrintPaged(lines);

            PrintTotalLine(fined, 32);
            Console.WriteLine($"  Barangays with fines: {rows.Count} of {BarangayList.Count}");
            ConsoleUI.Pause();
        }

        private static void ShowUnpaid(List<Report> fined)
        {
            ConsoleUI.Header("UNPAID FINES (OUTSTANDING)");
            if (!HasFines(fined)) return;

            List<Report> unpaid = fined.Where(r => !r.FinePaid).OrderBy(r => r.OccurredAt).ToList();
            if (unpaid.Count == 0)
            {
                Console.WriteLine("  All fines have been paid.");
                ConsoleUI.Pause();
                return;
            }

            DateTime today = DateTime.Today;
            List<string> lines = new List<string>();
            lines.Add($"  {ConsoleUI.Fit("ID", 6)}{ConsoleUI.Fit("Date", 12)}{ConsoleUI.Fit("Plate", 11)}{ConsoleUI.Fit("Barangay", 18)}" +
                      $"{ConsoleUI.Fit("Violation", 22)}{ConsoleUI.Fit("Fine (PHP)", 12)}Age");
            lines.Add("  " + new string('-', 92));
            foreach (Report r in unpaid)
            {
                int ageDays = (today - r.OccurredAt.Date).Days;
                lines.Add($"  {ConsoleUI.Fit(r.ReportId.ToString(), 6)}{ConsoleUI.Fit(r.OccurredAt.ToString("yyyy-MM-dd"), 12)}" +
                          $"{ConsoleUI.Fit(r.PlateNumber, 11)}{ConsoleUI.Fit(r.Barangay, 18)}{ConsoleUI.Fit(r.ViolationType, 22)}" +
                          $"{ConsoleUI.Fit(Money(r.FineAmount), 12)}{ageDays} days");
            }
            ConsoleUI.PrintPaged(lines);

            Console.WriteLine();
            Console.WriteLine("  Aging of unpaid fines:");
            PrintAgingLine("0 - 30 days", unpaid.Where(r => (today - r.OccurredAt.Date).Days <= 30));
            PrintAgingLine("31 - 60 days", unpaid.Where(r => (today - r.OccurredAt.Date).Days > 30 && (today - r.OccurredAt.Date).Days <= 60));
            PrintAgingLine("Over 60 days", unpaid.Where(r => (today - r.OccurredAt.Date).Days > 60));
            Console.WriteLine($"  Total unpaid: {unpaid.Count} fine(s), PHP {Money(unpaid.Sum(r => r.FineAmount))}");
            ConsoleUI.Pause();
        }

        private static void ShowByOfficer(List<Report> fined)
        {
            ConsoleUI.Header("COLLECTIONS BY OFFICER");
            if (!HasFines(fined)) return;

            List<Report> paid = fined.Where(r => r.FinePaid).ToList();
            if (paid.Count == 0)
            {
                Console.WriteLine("  No payments have been recorded yet.");
                ConsoleUI.Pause();
                return;
            }

            var rows = paid.GroupBy(r => r.CollectedBy == "" ? "(unknown)" : r.CollectedBy)
                           .Select(g => new { Name = g.Key, Count = g.Count(), Total = g.Sum(r => r.FineAmount) })
                           .OrderByDescending(x => x.Total).ThenBy(x => x.Name).ToList();

            Console.WriteLine($"  {ConsoleUI.Fit("Collected by", 36)}{ConsoleUI.Fit("Payments", 10)}Amount (PHP)");
            Console.WriteLine("  " + new string('-', 62));
            foreach (var row in rows)
            {
                Console.WriteLine($"  {ConsoleUI.Fit(row.Name, 36)}{ConsoleUI.Fit(row.Count.ToString(), 10)}{Money(row.Total)}");
            }
            Console.WriteLine("  " + new string('-', 62));
            Console.WriteLine($"  {ConsoleUI.Fit("TOTAL COLLECTED", 36)}{ConsoleUI.Fit(paid.Count.ToString(), 10)}{Money(paid.Sum(r => r.FineAmount))}");
            ConsoleUI.Pause();
        }

        private static bool HasFines(List<Report> fined)
        {
            if (fined.Count > 0) return true;
            Console.WriteLine("  No fines have been assessed yet.");
            Console.WriteLine("  A fine is created when an officer verifies a report.");
            ConsoleUI.Pause();
            return false;
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("N2");
        }

        private static string Rate(decimal collected, decimal assessed)
        {
            if (assessed == 0) return "-";
            return (collected / assessed * 100m).ToString("0") + "%";
        }

        private static decimal PaidSince(List<Report> fined, DateTime since)
        {
            return fined.Where(r => r.FinePaid && r.PaidOn.HasValue && r.PaidOn.Value.Date >= since.Date)
                        .Sum(r => r.FineAmount);
        }

        private static void PrintTotalLine(List<Report> fined, int labelWidth)
        {
            decimal assessed = fined.Sum(r => r.FineAmount);
            decimal collected = fined.Where(r => r.FinePaid).Sum(r => r.FineAmount);
            Console.WriteLine("  " + new string('-', 76));
            Console.WriteLine($"  Total: {fined.Count} fine(s)   Assessed PHP {Money(assessed)}   " +
                              $"Collected PHP {Money(collected)}   Unpaid PHP {Money(assessed - collected)}");
        }

        private static void PrintAgingLine(string label, IEnumerable<Report> items)
        {
            List<Report> list = items.ToList();
            Console.WriteLine($"    {ConsoleUI.Fit(label, 16)}{ConsoleUI.Fit(list.Count.ToString() + " fine(s)", 12)}PHP {Money(list.Sum(r => r.FineAmount))}");
        }
    }
}

