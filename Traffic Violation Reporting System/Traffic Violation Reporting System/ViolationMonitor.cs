using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public static class ViolationMonitor
    {
        public static void ShowAllBarangays(AppData data)
        {
            ConsoleUI.Header("VIOLATION MONITORING - ALL 80 BARANGAYS OF CEBU CITY");
            List<Report> all = data.Reports.GetAll();

            var rows = BarangayList.Names.Select(barangay =>
            {
                List<Report> mine = all.Where(r => r.Barangay == barangay).ToList();
                return new
                {
                    Name = barangay,
                    District = BarangayList.DistrictOf(barangay),
                    Total = mine.Count,
                    Pending = mine.Count(r => r.Status == ReportStatus.Submitted
                                           || r.Status == ReportStatus.UnderReview),
                    Verified = mine.Count(r => r.Status == ReportStatus.Verified),
                    Rejected = mine.Count(r => r.Status == ReportStatus.Rejected)
                };
            })
            .OrderByDescending(x => x.Verified)
            .ThenByDescending(x => x.Total)
            .ThenBy(x => x.Name)
            .ToList();

            List<string> lines = new List<string>();
            lines.Add($"  {ConsoleUI.Fit("#", 4)}{ConsoleUI.Fit("Barangay", 24)}{ConsoleUI.Fit("District", 10)}" +
                      $"{ConsoleUI.Fit("Reports", 9)}{ConsoleUI.Fit("Pending", 9)}{ConsoleUI.Fit("Verified", 10)}Rejected");
            lines.Add("  " + new string('-', 74));

            int rank = 0;
            foreach (var r in rows)
            {
                rank++;
                lines.Add($"  {ConsoleUI.Fit(rank.ToString(), 4)}{ConsoleUI.Fit(r.Name, 24)}{ConsoleUI.Fit(r.District, 10)}" +
                          $"{ConsoleUI.Fit(r.Total.ToString(), 9)}{ConsoleUI.Fit(r.Pending.ToString(), 9)}" +
                          $"{ConsoleUI.Fit(r.Verified.ToString(), 10)}{r.Rejected}");
            }

            lines.Add("  " + new string('-', 74));
            lines.Add($"  {ConsoleUI.Fit("", 4)}{ConsoleUI.Fit("CITY TOTAL", 24)}{ConsoleUI.Fit("", 10)}" +
                      $"{ConsoleUI.Fit(rows.Sum(x => x.Total).ToString(), 9)}{ConsoleUI.Fit(rows.Sum(x => x.Pending).ToString(), 9)}" +
                      $"{ConsoleUI.Fit(rows.Sum(x => x.Verified).ToString(), 10)}{rows.Sum(x => x.Rejected)}");

            ConsoleUI.PrintPaged(lines);

            int withViolations = rows.Count(x => x.Verified > 0);
            int noReports = rows.Count(x => x.Total == 0);
            Console.WriteLine();
            Console.WriteLine($"  Barangays with at least one verified violation: {withViolations} of {BarangayList.Count}");
            Console.WriteLine($"  Barangays with no reports at all              : {noReports} of {BarangayList.Count}");
            ConsoleUI.Pause();
        }

        public static void ShowBarangay(AppData data)
        {
            ConsoleUI.Header("VIEW ONE BARANGAY");
            string? barangay = BarangayList.Pick("Barangay");
            if (barangay == null) return;

            List<Report> list = data.Reports.GetByBarangay(barangay);

            ConsoleUI.Header($"BARANGAY {barangay.ToUpper()} ({BarangayList.DistrictOf(barangay)} District)");
            if (list.Count == 0)
            {
                Console.WriteLine("  No reports have been filed for this barangay yet.");
                ConsoleUI.Pause();
                return;
            }

            Console.WriteLine($"  Total reports : {list.Count}");
            Console.WriteLine($"  Verified      : {list.Count(r => r.Status == ReportStatus.Verified)}");
            Console.WriteLine($"  Pending       : {list.Count(r => r.Status == ReportStatus.Submitted || r.Status == ReportStatus.UnderReview)}");
            Console.WriteLine($"  Rejected      : {list.Count(r => r.Status == ReportStatus.Rejected)}");
            Console.WriteLine();
            ConsoleUI.PrintReportTable(list);

            while (true)
            {
                Console.WriteLine();
                Console.Write("Enter a Report ID to see its details (or press Enter to go back): ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input == "") return;

                if (int.TryParse(input, out int id))
                {
                    Report? found = list.Find(r => r.ReportId == id);
                    if (found != null)
                    {
                        Console.WriteLine();
                        Console.WriteLine(found.ToString());
                        continue;
                    }
                }
                Console.WriteLine("  That ID is not in this barangay's list.");
            }
        }

        public static void ShowAllReports(AppData data)
        {
            ConsoleUI.Header("ALL REPORTS");
            string[] options = { "All reports", "Submitted", "Under review", "Verified", "Rejected" };
            int choice = ConsoleUI.ChooseIndex("Show which reports?", options);

            List<Report> list;
            switch (choice)
            {
                case 1: list = data.Reports.GetByStatus(ReportStatus.Submitted); break;
                case 2: list = data.Reports.GetByStatus(ReportStatus.UnderReview); break;
                case 3: list = data.Reports.GetByStatus(ReportStatus.Verified); break;
                case 4: list = data.Reports.GetByStatus(ReportStatus.Rejected); break;
                default: list = data.Reports.GetAll(); break;
            }

            Console.WriteLine();
            if (list.Count == 0)
            {
                Console.WriteLine("  No reports found.");
            }
            else
            {
                Console.WriteLine($"  {list.Count} report(s):");
                ConsoleUI.PrintReportTable(list);
            }
            ConsoleUI.Pause();
        }

        public static void ShowStatistics(AppData data)
        {
            ConsoleUI.Header("VIOLATION STATISTICS - CEBU CITY");
            List<Report> all = data.Reports.GetAll();
            List<Report> verified = all.Where(r => r.Status == ReportStatus.Verified).ToList();

            Console.WriteLine($"  Total reports filed   : {all.Count}");
            Console.WriteLine($"  Pending review        : {all.Count(r => r.Status == ReportStatus.Submitted || r.Status == ReportStatus.UnderReview)}");
            Console.WriteLine($"  Verified violations   : {verified.Count}");
            Console.WriteLine($"  Rejected reports      : {all.Count(r => r.Status == ReportStatus.Rejected)}");

            Console.WriteLine();
            Console.WriteLine("  Verified violations by district:");
            Console.WriteLine($"    North District (46 barangays): {verified.Count(r => BarangayList.DistrictOf(r.Barangay) == "North")}");
            Console.WriteLine($"    South District (34 barangays): {verified.Count(r => BarangayList.DistrictOf(r.Barangay) == "South")}");

            Console.WriteLine();
            Console.WriteLine("  Top 5 barangays (verified violations):");
            var topBarangays = verified.GroupBy(r => r.Barangay)
                                       .Select(g => new { Name = g.Key, Count = g.Count() })
                                       .OrderByDescending(x => x.Count).ThenBy(x => x.Name).Take(5).ToList();
            if (topBarangays.Count == 0) Console.WriteLine("    (none yet)");
            foreach (var b in topBarangays) Console.WriteLine($"    {ConsoleUI.Fit(b.Name, 26)}{b.Count}");

            Console.WriteLine();
            Console.WriteLine("  Top 5 violation types (verified):");
            var topTypes = verified.GroupBy(r => r.ViolationType)
                                   .Select(g => new { Name = g.Key, Count = g.Count() })
                                   .OrderByDescending(x => x.Count).ThenBy(x => x.Name).Take(5).ToList();
            if (topTypes.Count == 0) Console.WriteLine("    (none yet)");
            foreach (var t in topTypes) Console.WriteLine($"    {ConsoleUI.Fit(t.Name, 26)}{t.Count}");

            Console.WriteLine();
            Console.WriteLine("  Repeat violators (plates with 2 or more verified violations):");
            var repeat = verified.GroupBy(r => r.PlateKey)
                                 .Select(g => new { Plate = g.First().PlateNumber, Count = g.Count() })
                                 .Where(x => x.Count >= 2)
                                 .OrderByDescending(x => x.Count).ThenBy(x => x.Plate).Take(5).ToList();
            if (repeat.Count == 0) Console.WriteLine("    (none yet)");
            foreach (var p in repeat) Console.WriteLine($"    {ConsoleUI.Fit(p.Plate, 26)}{p.Count}");

            ConsoleUI.Pause();
        }
    }
}
