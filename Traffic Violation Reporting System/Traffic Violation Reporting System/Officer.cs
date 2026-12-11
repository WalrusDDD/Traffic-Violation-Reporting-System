using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class Officer : User
    {
        public Officer(int userId, string name, string badgeNumber, string passwordHash,
                       bool isActive, AppData data)
            : base(userId, name, badgeNumber, passwordHash, isActive, data)
        {
        }

        public string BadgeNumber => loginId;

        public override UserRole Role => UserRole.Officer;

        public override string GetExtra()
        {
            return "";
        }

        public override void ShowMenu()
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header($"OFFICER MENU  -  {name} ({BadgeNumber})");
                Console.WriteLine($"  Pending reports waiting: {data.Reports.GetPendingReports().Count}");
                Console.WriteLine();
                Console.WriteLine("  1. View Pending Reports");
                Console.WriteLine("  2. Review a Report");
                Console.WriteLine("  3. Search a Plate Number");
                Console.WriteLine("  4. Record a Fine Payment");
                Console.WriteLine("  5. Change Password");
                Console.WriteLine("  6. Logout");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 6);
                switch (choice)
                {
                    case 1:
                        ViewPendingReports();
                        ConsoleUI.Pause();
                        break;
                    case 2:
                        ReviewReport();
                        break;
                    case 3:
                        SearchPlate();
                        break;
                    case 4:
                        RecordFinePayment();
                        break;
                    case 5:
                        ChangePassword();
                        break;
                    case 6:
                        running = false;
                        break;
                }
            }
        }

        public void ViewPendingReports()
        {
            ConsoleUI.Header("PENDING REPORTS");

            List<Report> pending = data.Reports.GetPendingReports();
            if (pending.Count == 0)
            {
                Console.WriteLine("There are no pending reports.");
                return;
            }
            ConsoleUI.PrintReportTable(pending);
        }

        public void ReviewReport()
        {
            ViewPendingReports();

            List<Report> pending = data.Reports.GetPendingReports();
            if (pending.Count == 0)
            {
                ConsoleUI.Pause();
                return;
            }

            Console.WriteLine();
            Console.Write("Enter the Report ID to review (or press Enter to go back): ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (input == "") return;

            if (!int.TryParse(input, out int id) || data.Reports.FindById(id) is not Report report
                || !pending.Contains(report))
            {
                Console.WriteLine("  That ID is not in the pending list.");
                ConsoleUI.Pause();
                return;
            }

            string me = $"{name} ({BadgeNumber})";

            if (report.Status == ReportStatus.Submitted)
            {
                report.UpdateStatus(ReportStatus.UnderReview, "", me);
                data.Reports.SaveChanges();
            }

            Console.WriteLine();
            Console.WriteLine(report.ToString());
            Console.WriteLine();
            Console.WriteLine("  1. Mark as Verified (confirmed violation)");
            Console.WriteLine("  2. Mark as Rejected");
            Console.WriteLine("  3. Back (leave as Under Review)");

            int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 3);
            if (choice == 3) return;

            string remarks = ConsoleUI.ReadRequired("Remarks: ");
            ReportStatus newStatus = (choice == 1) ? ReportStatus.Verified : ReportStatus.Rejected;
            report.UpdateStatus(newStatus, remarks, me);

            if (newStatus == ReportStatus.Verified)
            {
                report.AssessFine(FineSchedule.GetFine(report.ViolationType));
            }
            data.Reports.SaveChanges();

            Console.WriteLine();
            Console.WriteLine($"Report {report.ReportId} is now marked as {newStatus}.");
            if (newStatus == ReportStatus.Verified)
            {
                Console.WriteLine($"Fine assessed: PHP {report.FineAmount:N2} (unpaid).");
            }
            ConsoleUI.Pause();
        }

        public void RecordFinePayment()
        {
            ConsoleUI.Header("RECORD A FINE PAYMENT");
            Console.Write("Enter the violator's plate number (or press Enter to go back): ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (input == "") return;

            if (!Report.IsValidPlate(input))
            {
                Console.WriteLine("  That does not look like a valid plate number.");
                ConsoleUI.Pause();
                return;
            }

            List<Report> unpaid = data.Reports.GetByPlate(input).Where(r => r.HasUnpaidFine).ToList();
            Console.WriteLine();
            if (unpaid.Count == 0)
            {
                Console.WriteLine($"  No unpaid fines for {input.ToUpper()}.");
                ConsoleUI.Pause();
                return;
            }

            Console.WriteLine($"  Unpaid fines for {input.ToUpper()}:");
            Console.WriteLine();
            Console.WriteLine($"  {ConsoleUI.Fit("ID", 6)}{ConsoleUI.Fit("Date", 12)}{ConsoleUI.Fit("Violation", 28)}Fine (PHP)");
            Console.WriteLine("  " + new string('-', 60));
            foreach (Report r in unpaid)
            {
                Console.WriteLine($"  {ConsoleUI.Fit(r.ReportId.ToString(), 6)}{ConsoleUI.Fit(r.OccurredAt.ToString("yyyy-MM-dd"), 12)}" +
                                  $"{ConsoleUI.Fit(r.ViolationType, 28)}{r.FineAmount:N2}");
            }
            Console.WriteLine();
            Console.WriteLine($"  Total unpaid: PHP {unpaid.Sum(x => x.FineAmount):N2}");

            Console.WriteLine();
            Console.Write("Enter the Report ID being paid (or press Enter to go back): ");
            string idText = (Console.ReadLine() ?? "").Trim();
            if (idText == "") return;

            if (!int.TryParse(idText, out int id) || unpaid.Find(x => x.ReportId == id) is not Report report)
            {
                Console.WriteLine("  That ID is not in the unpaid list.");
                ConsoleUI.Pause();
                return;
            }

            Console.WriteLine();
            if (!ConsoleUI.Confirm($"Collect PHP {report.FineAmount:N2} for report {report.ReportId}?"))
            {
                Console.WriteLine("  Payment was not recorded.");
                ConsoleUI.Pause();
                return;
            }

            string receipt = $"OR-{DateTime.Now:yyyyMMdd}-{report.ReportId:D4}";
            report.MarkPaid(DateTime.Now, receipt, $"{name} ({BadgeNumber})");
            data.Reports.SaveChanges();

            Console.WriteLine();
            Console.WriteLine($"  Payment recorded. Official receipt no.: {receipt}");
            ConsoleUI.Pause();
        }

        public void SearchPlate()
        {
            ConsoleUI.Header("SEARCH A PLATE NUMBER");
            Console.Write("Enter plate number (or press Enter to go back): ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (input == "") return;

            if (!Report.IsValidPlate(input))
            {
                Console.WriteLine("  That does not look like a valid plate number.");
                ConsoleUI.Pause();
                return;
            }

            List<Report> found = data.Reports.GetByPlate(input);
            Console.WriteLine();
            if (found.Count == 0)
            {
                Console.WriteLine($"  No reports found for {input.ToUpper()}.");
            }
            else
            {
                int verified = found.Count(r => r.Status == ReportStatus.Verified);
                Console.WriteLine($"  {found.Count} report(s) for {input.ToUpper()}, {verified} verified.");
                Console.WriteLine();
                ConsoleUI.PrintReportTable(found);
            }
            ConsoleUI.Pause();
        }
    }
}
