using System;
using System.Text;
using System.Threading;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class Program
    {
        private static AppData data = new AppData();

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            data.Load();

            bool running = true;
            while (running)
            {
                ShowMainMenu();
                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 4);
                switch (choice)
                {
                    case 1: Login(); break;
                    case 2: SignUpReporter(); break;
                    case 3: VehicleOwnerPortal.Run(data); break;
                    case 4: running = false; break;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Thank you for using the Traffic Violation Reporting System. Drive safe!");
        }

        private static void ShowMainMenu()
        {
            ConsoleUI.Header("TRAFFIC VIOLATION REPORTING SYSTEM - CEBU CITY");
            Console.WriteLine("  (School simulation - not connected to any real LTO/CCTO system)");
            Console.WriteLine();
            Console.WriteLine("  1. Login (Reporter / Officer / Department Head)");
            Console.WriteLine("  2. Sign Up as a Reporter");
            Console.WriteLine("  3. Vehicle Owners: Check a Plate Number");
            Console.WriteLine("  4. Exit");
            Console.WriteLine();
            Console.WriteLine("  Demo logins (first run):");
            Console.WriteLine("    Department Head depthead / head123");
            Console.WriteLine("    Officer         badge CTO-001 / officer123");
            Console.WriteLine("    Reporter        Demo Reporter / demo123");
            Console.WriteLine();
        }

        private static void Login()
        {
            string[] roles = { "Reporter", "Officer", "Department Head" };
            ConsoleUI.Header("LOGIN");
            int index = ConsoleUI.ChooseIndex("Login as:", roles);
            Console.WriteLine();

            UserRole role;
            string loginId;
            switch (index)
            {
                case 0:
                    role = UserRole.Reporter;
                    loginId = ConsoleUI.ReadRequired("Full name: ");
                    break;
                case 1:
                    role = UserRole.Officer;
                    loginId = ConsoleUI.ReadRequired("Badge number: ");
                    break;
                default:
                    role = UserRole.DepartmentHead;
                    loginId = ConsoleUI.ReadRequired("Username: ");
                    break;
            }

            string password = ConsoleUI.ReadPassword("Password: ");
            User? user = data.Accounts.Authenticate(role, loginId, password);

            if (user == null)
            {
                Console.WriteLine();
                Console.WriteLine("  Wrong login details. Please check and try again.");
                ConsoleUI.Pause();
                return;
            }
            if (!user.IsActive)
            {
                Console.WriteLine();
                Console.WriteLine("  This account has been deactivated. Please contact the department.");
                ConsoleUI.Pause();
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"  Welcome, {user.GetName()}!");
            Thread.Sleep(800);
            user.ShowMenu();
        }

        private static void SignUpReporter()
        {
            ConsoleUI.Header("SIGN UP AS A REPORTER");
            string name;
            while (true)
            {
                name = ConsoleUI.ReadRequired("Full name (you will use this to log in): ");
                if (data.Accounts.LoginIdExists(UserRole.Reporter, name))
                {
                    Console.WriteLine("  A reporter with that name already exists. Add a middle initial or log in instead.");
                    continue;
                }
                break;
            }

            string contact = ConsoleUI.ReadRequired("Contact number: ");
            string password = ConsoleUI.ReadNewPassword();

            Reporter reporter = new Reporter(data.Accounts.GenerateId(), name,
                                             User.HashPassword(password), true, data, contact);
            data.Accounts.Add(reporter);

            Console.WriteLine();
            Console.WriteLine($"  Account created! You can now log in as a Reporter, {name}.");
            ConsoleUI.Pause();
        }
    }
}
