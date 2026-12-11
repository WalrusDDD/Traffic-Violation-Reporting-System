using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class DepartmentHead : User
    {
        public DepartmentHead(int userId, string name, string username, string passwordHash,
                              bool isActive, AppData data)
            : base(userId, name, username, passwordHash, isActive, data)
        {
        }

        public override UserRole Role => UserRole.DepartmentHead;

        public override string GetExtra()
        {
            return "";
        }

        public override void ShowMenu()
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header($"DEPARTMENT HEAD MENU  -  {name}");
                Console.WriteLine($"  Pending reports waiting for officers: {data.Reports.GetPendingReports().Count}");
                Console.WriteLine();
                Console.WriteLine("   1. Monitor All Barangays (80 barangays of Cebu City)");
                Console.WriteLine("   2. View One Barangay");
                Console.WriteLine("   3. View All Reports");
                Console.WriteLine("   4. Violation Statistics");
                Console.WriteLine("   5. Violation Graphs (bars and frequency polygon)");
                Console.WriteLine("   6. Financial Report (fines)");
                Console.WriteLine("   7. System Overview");
                Console.WriteLine("   8. Manage Accounts");
                Console.WriteLine("   9. Reset All Report Data");
                Console.WriteLine("  10. Change Password");
                Console.WriteLine("  11. Logout");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 11);
                switch (choice)
                {
                    case 1: ViolationMonitor.ShowAllBarangays(data); break;
                    case 2: ViolationMonitor.ShowBarangay(data); break;
                    case 3: ViolationMonitor.ShowAllReports(data); break;
                    case 4: ViolationMonitor.ShowStatistics(data); break;
                    case 5: ViolationGraph.Show(data); break;
                    case 6: FinancialReport.Show(data); break;
                    case 7: ShowSystemOverview(); break;
                    case 8: ManageAccounts(); break;
                    case 9: ResetReports(); break;
                    case 10: ChangePassword(); break;
                    case 11: running = false; break;
                }
            }
        }
        public void ShowSystemOverview()
        {
            ConsoleUI.Header("SYSTEM OVERVIEW");

            Console.WriteLine("  Accounts:");
            foreach (UserRole role in Enum.GetValues(typeof(UserRole)))
            {
                List<User> list = data.Accounts.GetByRole(role);
                Console.WriteLine($"    {ConsoleUI.Fit(role.ToString(), 18)}{list.Count} ({list.Count(u => u.IsActive)} active)");
            }

            List<Report> all = data.Reports.GetAll();
            Console.WriteLine();
            Console.WriteLine("  Reports:");
            Console.WriteLine($"    {ConsoleUI.Fit("Total", 18)}{all.Count}");
            foreach (ReportStatus status in Enum.GetValues(typeof(ReportStatus)))
            {
                Console.WriteLine($"    {ConsoleUI.Fit(status.ToString(), 18)}{all.Count(r => r.Status == status)}");
            }
            ConsoleUI.Pause();
        }

        public void ManageAccounts()
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header("MANAGE ACCOUNTS");
                Console.WriteLine("  1. View All Accounts");
                Console.WriteLine("  2. Add an Officer");
                Console.WriteLine("  3. Add a Department Head");
                Console.WriteLine("  4. Activate / Deactivate an Account");
                Console.WriteLine("  5. Reset an Account's Password");
                Console.WriteLine("  6. Back");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 6);

                List<User> others = data.Accounts.GetAll().Where(u => u.Id != userId).ToList();
                switch (choice)
                {
                    case 1:
                        ConsoleUI.Header("ALL ACCOUNTS");
                        AccountTools.ShowAccounts(data.Accounts.GetAll());
                        ConsoleUI.Pause();
                        break;
                    case 2: AccountTools.CreateOfficer(data); break;
                    case 3: AccountTools.CreateDepartmentHead(data); break;
                    case 4: AccountTools.ToggleActive(data, others); break;
                    case 5: AccountTools.ResetPassword(data, others); break;
                    case 6: running = false; break;
                }
            }
        }

        public void ResetReports()
        {
            ConsoleUI.Header("RESET ALL REPORT DATA");
            Console.WriteLine($"  This will permanently delete all {data.Reports.GetAll().Count} report(s).");
            Console.WriteLine("  Accounts are not affected.");
            Console.WriteLine();

            Console.Write("Type RESET to confirm (or press Enter to cancel): ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (input == "RESET")
            {
                data.Reports.ClearAll();
                Console.WriteLine("  All reports have been deleted.");
            }
            else
            {
                Console.WriteLine("  Cancelled. Nothing was deleted.");
            }
            ConsoleUI.Pause();
        }
    }
}
