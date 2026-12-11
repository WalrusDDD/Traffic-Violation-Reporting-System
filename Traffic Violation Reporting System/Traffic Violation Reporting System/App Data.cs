using System;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class AppData
    {
        public FileHandler Files { get; }
        public AccountManager Accounts { get; }
        public ReportManager Reports { get; }

        public AppData()
        {
            Files = new FileHandler();
            Accounts = new AccountManager(Files);
            Reports = new ReportManager(Files);
        }
        public void Load()
        {
            Reports.Load();
            Accounts.Load(this);
            if (Accounts.Count == 0) SeedDefaultData();
        }
        private void SeedDefaultData()
        {
            Accounts.Add(new DepartmentHead(Accounts.GenerateId(), "Department Head", "depthead",
                                            User.HashPassword("head123"), true, this));

            Officer officer = new Officer(Accounts.GenerateId(), "Juan Dela Cruz", "CTO-001",
                                          User.HashPassword("officer123"), true, this);
            Accounts.Add(officer);

            Reporter reporter = new Reporter(Accounts.GenerateId(), "Demo Reporter",
                                             User.HashPassword("demo123"), true, this, "09171234567");
            Accounts.Add(reporter);
            string by = $"{officer.GetName()} ({officer.LoginId})";
            DateTime now = DateTime.Now;

            void AddSample(string violation, string plate, string vehicle, string barangay,
                           string location, int daysAgo, string description,
                           ReportStatus status, string remarks, bool paid = false)
            {
                string reviewer = status == ReportStatus.Submitted ? "" : by;
                Report sample = new Report(Reports.GenerateReportId(), reporter.Id, violation, plate,
                    vehicle, barangay, location, now.AddDays(-daysAgo), description, status, remarks, reviewer);
                if (status == ReportStatus.Verified)
                {
                    sample.AssessFine(FineSchedule.GetFine(violation));
                    if (paid) sample.MarkPaid(now, $"OR-{now:yyyyMMdd}-{sample.ReportId:D4}", by);
                }
                Reports.AddReport(sample);
            }

            AddSample("Illegal parking", "ABC 1234", "Car", "Lahug", "Salinas Drive", 6,
                      "Parked on the sidewalk and blocked pedestrians.", ReportStatus.Verified, "Confirmed from the photo.", true);
            AddSample("Running a red light", "ABC 1234", "Car", "Lahug", "Gov. M. Cuenco Ave. intersection", 5,
                      "Crossed while the light was red.", ReportStatus.Verified, "Confirmed by CCTV.");
            AddSample("Illegal parking", "ABC 1234", "Car", "Banilad", "Banilad Town Centre entrance", 4,
                      "Double parked near the entrance.", ReportStatus.Verified, "Confirmed on site.");
            AddSample("No helmet", "NBA 4521", "Motorcycle", "Guadalupe", "V. Rama Avenue", 4,
                      "Rider and passenger had no helmets.", ReportStatus.Verified, "Confirmed.", true);
            AddSample("Reckless driving", "KJL 3345", "Van / SUV", "Mabolo", "Mabolo Church area", 3,
                      "Weaving between lanes at high speed.", ReportStatus.Rejected, "Not enough details to identify the vehicle.");
            AddSample("Illegal parking", "XYZ 987", "Truck", "Labangon", "Labangon Road", 2,
                      "Truck parked on a narrow road.", ReportStatus.Submitted, "");
            AddSample("Overloading", "TBA 5566", "Jeepney", "Talamban", "Talamban Road", 1,
                      "Passengers hanging on the back.", ReportStatus.UnderReview, "");
            AddSample("Speeding", "NBA 4521", "Motorcycle", "Basak San Nicolas", "Natalio Bacalso Avenue", 0,
                      "Very fast through a busy market area.", ReportStatus.Submitted, "");
        }
    }
}
