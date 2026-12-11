using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TrafficViolationReporting
{
    public static class FrequencyPolygon
    {
        private const int ColumnWidth = 6;
        private const int MaxRows = 12;
        public static void ShowByMonth(List<Report> all)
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

            var classes = new List<(string Label, int Count)>();
            for (int m = 1; m <= 12; m++)
            {
                int month = m;
                string label = CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(m);
                int count = all.Count(r => r.OccurredAt.Year == year && r.OccurredAt.Month == month);
                classes.Add((label, count));
            }
            Draw($"FREQUENCY POLYGON - REPORTED VIOLATIONS PER MONTH, {year}", classes, "Month");
        }

        public static void ShowByYear(List<Report> all)
        {
            if (all.Count == 0)
            {
                ConsoleUI.Header("FREQUENCY POLYGON - REPORTED VIOLATIONS PER YEAR");
                Console.WriteLine("  No reports have been filed yet.");
                ConsoleUI.Pause();
                return;
            }

            int firstYear = all.Min(r => r.OccurredAt.Year);
            int lastYear = all.Max(r => r.OccurredAt.Year);

            var classes = new List<(string Label, int Count)>();
            for (int y = firstYear; y <= lastYear; y++)
            {
                int year = y;
                classes.Add((year.ToString(), all.Count(r => r.OccurredAt.Year == year)));
            }
            Draw("FREQUENCY POLYGON - REPORTED VIOLATIONS PER YEAR", classes, "Year");
        }

        private static void Draw(string title, List<(string Label, int Count)> classes, string xTitle)
        {
            ConsoleUI.Header(title);

            int total = classes.Sum(c => c.Count);
            if (total == 0)
            {
                Console.WriteLine("  No reported violations in this period.");
                ConsoleUI.Pause();
                return;
            }

            int maxCount = classes.Max(c => c.Count);
            int height = Math.Min(maxCount, MaxRows);

            var points = new List<(string Label, int Count, bool Anchor)>();
            points.Add(("", 0, true));
            foreach (var c in classes) points.Add((c.Label, c.Count, false));
            points.Add(("", 0, true));

            int width = points.Count * ColumnWidth;
            char[,] grid = new char[height + 1, width];

            int[] centerX = new int[points.Count];
            int[] rowOf = new int[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                centerX[i] = i * ColumnWidth + ColumnWidth / 2;
                rowOf[i] = (int)Math.Round((double)points[i].Count * height / maxCount);
            }

            for (int i = 0; i < points.Count - 1; i++)
            {
                int x0 = centerX[i];
                int x1 = centerX[i + 1];
                int previousRow = rowOf[i];

                for (int x = x0; x <= x1; x++)
                {
                    double t = (double)(x - x0) / (x1 - x0);
                    int row = (int)Math.Round(rowOf[i] + t * (rowOf[i + 1] - rowOf[i]));
                    int low = Math.Min(previousRow, row);
                    int high = Math.Max(previousRow, row);
                    for (int r = low; r <= high; r++) grid[r, x] = '*';
                    previousRow = row;
                }
            }

            for (int i = 0; i < points.Count; i++)
            {
                if (!points[i].Anchor) grid[rowOf[i], centerX[i]] = '●';
            }

            Console.WriteLine("  Number of reported violations");
            Console.WriteLine();
            for (int r = height; r >= 0; r--)
            {
                int axisValue = (int)Math.Round((double)maxCount * r / height);
                string axis = $"  {axisValue,4} {(r == 0 ? "+" : "|")}";

                StringBuilder line = new StringBuilder();
                for (int x = 0; x < width; x++)
                {
                    char ch = grid[r, x];
                    if (ch == '\0') ch = (r == 0) ? '-' : ' ';
                    line.Append(ch);
                }
                Console.WriteLine(axis + line);
            }

            StringBuilder labels = new StringBuilder(new string(' ', 8));
            foreach (var p in points) labels.Append(Center(p.Label, ColumnWidth));
            Console.WriteLine(labels.ToString());
            Console.WriteLine(new string(' ', 8) + xTitle);

            Console.WriteLine();
            Console.WriteLine("  ●  number of reported violations in that period    *  line joining the points");
            Console.WriteLine("  (the polygon starts and ends on the x-axis at 0)");
            Console.WriteLine();
            Console.WriteLine("  Values: " + string.Join("   ", classes.Select(c => $"{c.Label}={c.Count}")));
            Console.WriteLine($"  Total reported: {total}");
            ConsoleUI.Pause();
        }

        private static string Center(string text, int width)
        {
            int left = Math.Max(0, (width - text.Length) / 2);
            return (new string(' ', left) + text).PadRight(width);
        }
    }
}
