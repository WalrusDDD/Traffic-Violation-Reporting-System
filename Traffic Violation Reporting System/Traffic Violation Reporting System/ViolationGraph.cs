using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public static class ViolationGraph
    {
        private const int MaxBarWidth = 40;
        public static void Show(AppData data)
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header("VIOLATION GRAPHS - REPORTED VIOLATIONS");
                Console.WriteLine("  1. Overview: this week, this month, this year");
                Console.WriteLine("  2. Last 7 days (one bar per day)");
                Console.WriteLine("  3. A month (one bar per week)");
                Console.WriteLine("  4. A year (one bar per month)");
                Console.WriteLine("  5. All years (one bar per year)");
                Console.WriteLine("  6. Frequency polygon: months of a year");
                Console.WriteLine("  7. Frequency polygon: years");
                Console.WriteLine("  8. Back");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 8);
                List<Report> all = data.Reports.GetAll();
                switch (choice)
                {
                    case 1: ShowOverview(all); break;
                    case 2: ShowLastSevenDays(all); break;
                    case 3: ShowMonth(all); break;
                    case 4: ShowYear(all); break;
                    case 5: ShowAllYears(all); break;
                    case 6: FrequencyPolygon.ShowByMonth(all); break;
                    case 7: FrequencyPolygon.ShowByYear(all); break;
                    case 8: running = false; break;
                }
            }
        }

        private static void ShowOverview(List<Report> all)
        {
            DateTime today = DateTime.Today;
            DateTime weekStart = today.AddDays(-6);

            var rows = new List<(string Label, int Total, int Verified)>();
            rows.Add(MakeRow("This week", all.Where(r => r.OccurredAt.Date >= weekStart)));
            rows.Add(MakeRow("This month", all.Where(r => r.OccurredAt.Year == today.Year
                                                        && r.OccurredAt.Month == today.Month)));
            rows.Add(MakeRow("This year", all.Where(r => r.OccurredAt.Year == today.Year)));

            DrawBars("REPORTED VIOLATIONS - WEEK / MONTH / YEAR", rows);
        }

        private static void ShowLastSevenDays(List<Report> all)
        {
            var rows = new List<(string Label, int Total, int Verified)>();
            for (int daysAgo = 6; daysAgo >= 0; daysAgo--)
            {
                DateTime day = DateTime.Today.AddDays(-daysAgo);
                string label = day.ToString("ddd MM-dd", CultureInfo.InvariantCulture);
                rows.Add(MakeRow(label, all.Where(r => r.OccurredAt.Date == day)));
            }
            DrawBars("REPORTED VIOLATIONS - LAST 7 DAYS", rows);
        }

        private static void ShowMonth(List<Report> all)
        {
            Console.WriteLine();
            Console.Write("Month to show (yyyy-MM, e.g. 2026-11, or press Enter for this month): ");
            string input = (Console.ReadLine() ?? "").Trim();

            DateTime month = DateTime.Today;
            if (input != "" && !DateTime.TryParseExact(input, "yyyy-MM", CultureInfo.InvariantCulture,
                                                       DateTimeStyles.None, out month))
            {
                Console.WriteLine("  Invalid month. Use the format yyyy-MM (example: 2026-11).");
                ConsoleUI.Pause();
                return;
            }

            int year = month.Year;
            int monthNumber = month.Month;
            int daysInMonth = DateTime.DaysInMonth(year, monthNumber);

            var rows = new List<(string Label, int Total, int Verified)>();
            for (int start = 1; start <= daysInMonth; start += 7)
            {
                int first = start;
                int last = Math.Min(start + 6, daysInMonth);
                int weekNumber = (start - 1) / 7 + 1;

                var inWeek = all.Where(r => r.OccurredAt.Year == year
                                         && r.OccurredAt.Month == monthNumber
                                         && r.OccurredAt.Day >= first
                                         && r.OccurredAt.Day <= last);
                rows.Add(MakeRow($"Week {weekNumber} ({first}-{last})", inWeek));
            }

            string title = month.ToString("MMMM yyyy", CultureInfo.InvariantCulture).ToUpper();
            DrawBars($"REPORTED VIOLATIONS - {title}", rows);
        }

        private static void ShowYear(List<Report> all)
        {
            Console.WriteLine();
            Console.Write("Year to show (e.g. 2026, or press Enter for this year): ");
            string input = (Console.ReadLine() ?? "").Trim();

            int year = DateTime.Today.Year;
            if (input != "" && (!int.TryParse(input, out year) || year < 2000 || year > 2100))
            {
                Console.WriteLine("  Invalid year. Enter a year between 2000 and 2100.");
                ConsoleUI.Pause();
                return;
            }

            var rows = new List<(string Label, int Total, int Verified)>();
            for (int m = 1; m <= 12; m++)
            {
                int monthNumber = m;
                string label = CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(m);
                rows.Add(MakeRow(label, all.Where(r => r.OccurredAt.Year == year
                                                    && r.OccurredAt.Month == monthNumber)));
            }
            DrawBars($"REPORTED VIOLATIONS - YEAR {year}", rows);
        }

        private static void ShowAllYears(List<Report> all)
        {
            if (all.Count == 0)
            {
                ConsoleUI.Header("REPORTED VIOLATIONS - ALL YEARS");
                Console.WriteLine("  No reports have been filed yet.");
                ConsoleUI.Pause();
                return;
            }

            int firstYear = all.Min(r => r.OccurredAt.Year);
            int lastYear = all.Max(r => r.OccurredAt.Year);

            var rows = new List<(string Label, int Total, int Verified)>();
            for (int y = firstYear; y <= lastYear; y++)
            {
                int year = y;
                rows.Add(MakeRow(year.ToString(), all.Where(r => r.OccurredAt.Year == year)));
            }
            DrawBars("REPORTED VIOLATIONS - ALL YEARS", rows);
        }

        private static (string Label, int Total, int Verified) MakeRow(string label, IEnumerable<Report> reports)
        {
            List<Report> list = reports.ToList();
            return (label, list.Count, list.Count(r => r.Status == ReportStatus.Verified));
        }

        private static void DrawBars(string title, List<(string Label, int Total, int Verified)> rows)
        {
            ConsoleUI.Header(title);

            int max = rows.Max(r => r.Total);
            int grandTotal = rows.Sum(r => r.Total);
            if (grandTotal == 0)
            {
                Console.WriteLine("  No reported violations in this period.");
                ConsoleUI.Pause();
                return;
            }

            Console.WriteLine("  █ = verified violation     ░ = other reports (pending or rejected)");
            Console.WriteLine();

            foreach (var row in rows)
            {
                int barLength = row.Total == 0
                    ? 0
                    : Math.Max(1, (int)Math.Round((double)row.Total * MaxBarWidth / max));

                int verifiedLength = row.Total == 0
                    ? 0
                    : (int)Math.Round((double)barLength * row.Verified / row.Total);

                string bar = new string('█', verifiedLength) + new string('░', barLength - verifiedLength);
                Console.WriteLine($"  {ConsoleUI.Fit(row.Label, 16)}| {bar} {row.Total}");
            }

            Console.WriteLine("  " + new string('-', 16 + MaxBarWidth + 8));
            Console.WriteLine($"  Total reported: {grandTotal}     Verified: {rows.Sum(r => r.Verified)}");
            ConsoleUI.Pause();
        }
    }
}
