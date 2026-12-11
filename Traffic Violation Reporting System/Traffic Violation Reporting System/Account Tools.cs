using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public static class AccountTools
    {
        public static void ShowAccounts(List<User> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("  No accounts to show.");
                return;
            }

            Console.WriteLine($"  {ConsoleUI.Fit("ID", 5)}{ConsoleUI.Fit("Role", 17)}{ConsoleUI.Fit("Name", 26)}{ConsoleUI.Fit("Login ID", 22)}Status");
            Console.WriteLine("  " + new string('-', 78));
            foreach (User u in list)
            {
                Console.WriteLine($"  {ConsoleUI.Fit(u.Id.ToString(), 5)}{ConsoleUI.Fit(u.Role.ToString(), 17)}" +
                                  $"{ConsoleUI.Fit(u.GetName(), 26)}{ConsoleUI.Fit(u.LoginId, 22)}{(u.IsActive ? "Active" : "Deactivated")}");
            }
        }
        public static void CreateOfficer(AppData data)
        {
            ConsoleUI.Header("ADD A TRAFFIC OFFICER");
            string name = ConsoleUI.ReadRequired("Officer's full name: ");

            string badge;
            while (true)
            {
                badge = ConsoleUI.ReadRequired("Badge number (letters/numbers/dash, e.g. CTO-002): ").ToUpper();
                if (!Regex.IsMatch(badge, @"^[A-Z0-9-]{3,12}$"))
                {
                    Console.WriteLine("  Use 3-12 letters, numbers or dashes.");
                    continue;
                }
                if (data.Accounts.LoginIdExists(UserRole.Officer, badge))
                {
                    Console.WriteLine("  That badge number already has an account.");
                    continue;
                }
                break;
            }

            Console.WriteLine("Set a starting password for this officer:");
            string password = ConsoleUI.ReadNewPassword();

            Officer officer = new Officer(data.Accounts.GenerateId(), name, badge,
                                          User.HashPassword(password), true, data);
            data.Accounts.Add(officer);

            Console.WriteLine();
            Console.WriteLine($"Officer account created. Badge number: {badge}");
            ConsoleUI.Pause();
        }
        public static void CreateDepartmentHead(AppData data)
        {
            ConsoleUI.Header("ADD A DEPARTMENT HEAD");
            string name = ConsoleUI.ReadRequired("Full name: ");

            string username;
            while (true)
            {
                username = ConsoleUI.ReadRequired("Username (4-15 letters/numbers/underscore): ");
                if (!Regex.IsMatch(username, @"^[A-Za-z0-9_]{4,15}$"))
                {
                    Console.WriteLine("  Use 4-15 letters, numbers or underscores.");
                    continue;
                }
                if (data.Accounts.LoginIdExists(UserRole.DepartmentHead, username))
                {
                    Console.WriteLine("  That username is already taken.");
                    continue;
                }
                break;
            }

            string password = ConsoleUI.ReadNewPassword();

            DepartmentHead head = new DepartmentHead(data.Accounts.GenerateId(), name, username,
                                                     User.HashPassword(password), true, data);
            data.Accounts.Add(head);

            Console.WriteLine();
            Console.WriteLine($"Department head account created. Username: {username}");
            ConsoleUI.Pause();
        }
        public static void ToggleActive(AppData data, List<User> manageable)
        {
            User? user = PickAccount(manageable, "Activate / deactivate");
            if (user == null) return;

            user.SetActive(!user.IsActive);
            data.Accounts.Save();
            Console.WriteLine();
            Console.WriteLine($"{user.GetName()} is now {(user.IsActive ? "ACTIVE" : "DEACTIVATED")}.");
            ConsoleUI.Pause();
        }
        public static void ResetPassword(AppData data, List<User> manageable)
        {
            User? user = PickAccount(manageable, "Reset password");
            if (user == null) return;

            Console.WriteLine($"Setting a new password for {user.GetName()}:");
            string password = ConsoleUI.ReadNewPassword();
            user.SetPassword(password);
            data.Accounts.Save();
            Console.WriteLine();
            Console.WriteLine("Password has been reset.");
            ConsoleUI.Pause();
        }
        private static User? PickAccount(List<User> manageable, string title)
        {
            ConsoleUI.Header(title.ToUpper());
            if (manageable.Count == 0)
            {
                Console.WriteLine("  There are no accounts you can manage here.");
                ConsoleUI.Pause();
                return null;
            }

            ShowAccounts(manageable);
            Console.WriteLine();
            Console.Write("Enter the account ID (or press Enter to cancel): ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (input == "") return null;

            if (int.TryParse(input, out int id))
            {
                User? found = manageable.Find(u => u.Id == id);
                if (found != null) return found;
            }
            Console.WriteLine("  That ID is not in the list.");
            ConsoleUI.Pause();
            return null;
        }
    }
}
