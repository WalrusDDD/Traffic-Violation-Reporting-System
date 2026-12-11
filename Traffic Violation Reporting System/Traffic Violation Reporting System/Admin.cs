using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Traffic_Violation_Reporting_System
{
    public class Admin : User
    {
        public Admin(int userId, string name, string username, string passwordHash,
                     bool isActive, AppData data)
            : base(userId, name, username, passwordHash, isActive, data)
        {
        }

        public override UserRole Role => UserRole.Admin;

        public override string GetExtra()
        {
            return "";
        }

        public override void ShowMenu()
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header($"ADMIN MENU  -  {name}");
                Console.WriteLine("  1. System Overview");
                Console.WriteLine("  2. Monitor All Barangays");
                Console.WriteLine("  3. Manage Accounts");
                Console.WriteLine("  4. Reset All Report Data");
                Console.WriteLine("  5. Change Password");
                Console.WriteLine("  6. Logout");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 6);
                switch (choice)
                {
                    case 1: ShowSystemOverview(); break;
                    case 2: ViolationMonitor.ShowAllBarangays(data); break;
                    case 3: ManageAccounts(); break;
                    case 4: ResetReports(); break;
                    case 5: ChangePassword(); break;
                    case 6: running = false; break;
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
                Console.WriteLine("  2. Add a Department Head");
                Console.WriteLine("  3. Add an Officer");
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
                    case 2: AccountTools.CreateDepartmentHead(data); break;
                    case 3: AccountTools.CreateOfficer(data); break;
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
