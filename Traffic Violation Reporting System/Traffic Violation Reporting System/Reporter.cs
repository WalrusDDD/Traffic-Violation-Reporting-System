using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class Reporter : User
    {
        private string contactNumber;
        public static readonly string[] ViolationTypes =
        {
            "Speeding", "Reckless driving", "Running a red light", "Illegal parking",
            "No helmet", "Overloading", "Beating the traffic light", "Other"
        };

        public static readonly string[] VehicleTypes =
        {
            "Motorcycle", "Tricycle", "Car", "Van / SUV", "Jeepney", "Bus", "Truck", "Other"
        };

        public Reporter(int userId, string name, string passwordHash, bool isActive,
                        AppData data, string contactNumber)
            : base(userId, name, name, passwordHash, isActive, data)
        {
            this.contactNumber = contactNumber;
        }

        public string ContactNumber => contactNumber;

        public override UserRole Role => UserRole.Reporter;

        public override string GetExtra()
        {
            return contactNumber;
        }

        public override void ShowMenu()
        {
            bool running = true;
            while (running)
            {
                ConsoleUI.Header($"REPORTER MENU  -  {name}");
                Console.WriteLine("  1. Submit a Report");
                Console.WriteLine("  2. Track My Reports");
                Console.WriteLine("  3. Change Password");
                Console.WriteLine("  4. Logout");

                int choice = ConsoleUI.ReadMenuChoice("Enter choice: ", 1, 4);
                switch (choice)
                {
                    case 1: SubmitReport(); break;
                    case 2: TrackMyReports(); break;
                    case 3: ChangePassword(); break;
                    case 4: running = false; break;
                }
            }
        }

        public void SubmitReport()
        {
            ConsoleUI.Header("SUBMIT A TRAFFIC VIOLATION REPORT");

            string[] choices = ViolationTypes.Select(t => $"{t}  (fine: PHP {FineSchedule.GetFine(t):N2})").ToArray();
            string violationType = ViolationTypes[ConsoleUI.ChooseIndex("Select the violation type:", choices)];

            string plate;
            while (true)
            {
                Console.WriteLine();
                plate = ConsoleUI.ReadRequired("Plate number (e.g. ABC 1234): ");
                if (Report.IsValidPlate(plate)) break;
                Console.WriteLine("  Invalid plate number. Use 4-8 letters/numbers (e.g. ABC 1234 or NBA-123).");
            }

            string vehicleType = ConsoleUI.ChooseFromList("Select the vehicle type:", VehicleTypes);

            Console.WriteLine();
            string? barangay = BarangayList.Pick("Barangay where it happened");
            if (barangay == null)
            {
                Console.WriteLine("  Report cancelled.");
                ConsoleUI.Pause();
                return;
            }

            string location = ConsoleUI.ReadRequired("Street / landmark: ");
            DateTime when = ConsoleUI.ReadDateTime("Date and time (yyyy-MM-dd HH:mm, or type 'now'): ");

            Console.WriteLine();
            string description = ConsoleUI.ReadRequired("Describe what happened: ");

            Report report = new Report(data.Reports.GenerateReportId(), userId, violationType,
                                       plate, vehicleType, barangay, location, when, description);

            Console.WriteLine();
            Console.WriteLine("----- Please review your report -----");
            Console.WriteLine(report.ToString());
            Console.WriteLine("-------------------------------------");

            if (ConsoleUI.Confirm("Submit this report?") && report.Validate())
            {
                data.Reports.AddReport(report);
                Console.WriteLine();
                Console.WriteLine($"Report submitted! Your Report ID is {report.ReportId}.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Report was not submitted.");
            }
            ConsoleUI.Pause();
        }

        public void TrackMyReports()
        {
            ConsoleUI.Header("MY REPORTS");

            List<Report> myReports = data.Reports.GetReportsByReporter(userId);
            if (myReports.Count == 0)
            {
                Console.WriteLine("You have not submitted any reports yet.");
                ConsoleUI.Pause();
                return;
            }

            ConsoleUI.PrintReportTable(myReports);

            while (true)
            {
                Console.WriteLine();
                Console.Write("Enter a Report ID to see its details (or press Enter to go back): ");
                string input = (Console.ReadLine() ?? "").Trim();
                if (input == "") return;

                if (int.TryParse(input, out int id))
                {
                    Report? found = myReports.Find(r => r.ReportId == id);
                    if (found != null)
                    {
                        Console.WriteLine();
                        Console.WriteLine(found.ToString());
                        continue;
                    }
                }
                Console.WriteLine("  That ID is not in your list of reports.");
            }
        }
    }
}
