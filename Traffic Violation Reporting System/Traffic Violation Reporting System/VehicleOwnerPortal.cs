using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public static class VehicleOwnerPortal
    {
        private static string FineLine(Report r)
        {
            if (r.FineAmount <= 0) return "(no fine)";
            if (r.FinePaid) return $"PHP {r.FineAmount:N2} - PAID (receipt {r.ReceiptNumber})";
            return $"PHP {r.FineAmount:N2} - UNPAID";
        }

        public static void Run(AppData data)
        {
            while (true)
            {
                ConsoleUI.Header("VEHICLE OWNER - CHECK YOUR PLATE NUMBER");
                Console.WriteLine("  Find out if any verified violation was recorded for your vehicle.");
                Console.WriteLine();
                Console.Write("Enter plate number (or press Enter to go back): ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input == "") return;

                if (!Report.IsValidPlate(input))
                {
                    Console.WriteLine("  That does not look like a valid plate number (example: ABC 1234).");
                    ConsoleUI.Pause();
                    continue;
                }

                List<Report> found = data.Reports.GetByPlate(input);
                List<Report> verified = found.Where(r => r.Status == ReportStatus.Verified).ToList();
                int pending = found.Count(r => r.Status == ReportStatus.Submitted
                                            || r.Status == ReportStatus.UnderReview);

                Console.WriteLine();
                if (verified.Count == 0)
                {
                    Console.WriteLine($"  Good news! No verified violations found for {input.ToUpper()}.");
                }
                else
                {
                    Console.WriteLine($"  {input.ToUpper()} has {verified.Count} verified violation(s):");
                    foreach (Report r in verified)
                    {
                        Console.WriteLine();
                        Console.WriteLine($"  Report ID  : {r.ReportId}");
                        Console.WriteLine($"  Violation  : {r.ViolationType}");
                        Console.WriteLine($"  Date & Time: {r.OccurredAt:yyyy-MM-dd HH:mm}");
                        Console.WriteLine($"  Barangay   : {r.Barangay}");
                        Console.WriteLine($"  Location   : {r.Location}");
                        Console.WriteLine($"  Remarks    : {(r.Remarks == "" ? "(none)" : r.Remarks)}");
                        Console.WriteLine($"  Fine       : {FineLine(r)}");
                    }
                }

                if (verified.Count > 0)
                {
                    decimal due = verified.Where(x => x.HasUnpaidFine).Sum(x => x.FineAmount);
                    Console.WriteLine();
                    Console.WriteLine($"  Total fines still unpaid: PHP {due:N2}");
                    if (due > 0)
                    {
                        Console.WriteLine("  Please pay at the traffic department office. An officer will record your payment.");
                    }
                }

                if (pending > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine($"  Note: {pending} report(s) for this plate are still being reviewed by an officer.");
                }
                ConsoleUI.Pause();
            }
        }
    }
}