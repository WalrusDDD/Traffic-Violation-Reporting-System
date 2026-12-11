using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class FileHandler
    {
        private string accountsPath;
        private string reportsPath;

        private const string DateFormat = "yyyy-MM-dd HH:mm";

        public FileHandler()
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Data");
            try
            {
                Directory.CreateDirectory(folder);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: could not create the data folder. {ex.Message}");
            }

            accountsPath = Path.Combine(folder, "accounts.txt");
            reportsPath = Path.Combine(folder, "reports.txt");
        }

        public void SaveAccounts(List<User> users)
        {
            List<string> lines = new List<string>();
            foreach (User u in users)
            {
                lines.Add(string.Join("|", new object[]
                {
                    u.Id, u.Role, Clean(u.LoginId), u.PasswordHash,
                    Clean(u.GetName()), u.IsActive, Clean(u.GetExtra())
                }));
            }
            WriteLines(accountsPath, lines, "accounts");
        }

        public List<User> LoadAccounts(AppData data)
        {
            List<User> list = new List<User>();
            foreach (string line in ReadLines(accountsPath, "accounts"))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] p = line.Split('|');
                if (p.Length != 7) continue;
                if (!int.TryParse(p[0], out int id)) continue;
                string roleText = (p[1] == "Admin") ? "DepartmentHead" : p[1];
                if (!Enum.TryParse(roleText, out UserRole role)) continue;
                if (!bool.TryParse(p[5], out bool active)) continue;

                User? user = BuildUser(role, id, p, active, data);
                if (user != null) list.Add(user);
            }
            return list;
        }

        private static User? BuildUser(UserRole role, int id, string[] p, bool active, AppData data)
        {
            switch (role)
            {
                case UserRole.DepartmentHead:
                    return new DepartmentHead(id, p[4], p[2], p[3], active, data);
                case UserRole.Officer:
                    return new Officer(id, p[4], p[2], p[3], active, data);
                case UserRole.Reporter:
                    return new Reporter(id, p[4], p[3], active, data, p[6]);
                default:
                    return null;
            }
        }

        public void SaveReports(List<Report> reports)
        {
            List<string> lines = new List<string>();
            foreach (Report r in reports)
            {
                lines.Add(string.Join("|", new object[]
                {
                    r.ReportId, r.ReporterId, Clean(r.ViolationType), Clean(r.PlateNumber),
                    Clean(r.VehicleType), Clean(r.Barangay), Clean(r.Location),
                    r.OccurredAt.ToString(DateFormat, CultureInfo.InvariantCulture),
                    Clean(r.Description), r.Status, Clean(r.Remarks), Clean(r.ReviewedBy),
                    r.FineAmount.ToString("0.00", CultureInfo.InvariantCulture), r.FinePaid,
                    r.PaidOn.HasValue ? r.PaidOn.Value.ToString(DateFormat, CultureInfo.InvariantCulture) : "",
                    Clean(r.ReceiptNumber), Clean(r.CollectedBy)
                }));
            }
            WriteLines(reportsPath, lines, "reports");
        }

        public List<Report> LoadReports()
        {
            List<Report> list = new List<Report>();
            foreach (string line in ReadLines(reportsPath, "reports"))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] p = line.Split('|');
                if (p.Length != 12 && p.Length != 17) continue;
                if (!int.TryParse(p[0], out int id)) continue;
                if (!int.TryParse(p[1], out int reporterId)) continue;
                if (!DateTime.TryParseExact(p[7], DateFormat, CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime when)) continue;
                if (!Enum.TryParse(p[9], out ReportStatus status)) continue;

                decimal fine = 0m;
                bool paid = false;
                DateTime? paidOn = null;
                string receipt = "";
                string collector = "";
                if (p.Length == 17)
                {
                    if (!decimal.TryParse(p[12], NumberStyles.Number, CultureInfo.InvariantCulture, out fine)) continue;
                    if (!bool.TryParse(p[13], out paid)) continue;
                    if (p[14] != "")
                    {
                        if (!DateTime.TryParseExact(p[14], DateFormat, CultureInfo.InvariantCulture,
                                                    DateTimeStyles.None, out DateTime paidDate)) continue;
                        paidOn = paidDate;
                    }
                    receipt = p[15];
                    collector = p[16];
                }
                else if (status == ReportStatus.Verified)
                {
                    fine = FineSchedule.GetFine(p[2]);
                }

                list.Add(new Report(id, reporterId, p[2], p[3], p[4], p[5], p[6], when, p[8],
                                    status, p[10], p[11], fine, paid, paidOn, receipt, collector));
            }
            return list;
        }

        private static void WriteLines(string path, List<string> lines, string what)
        {
            try
            {
                File.WriteAllLines(path, lines);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not save {what}: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"No permission to save {what}: {ex.Message}");
            }
        }

        private static string[] ReadLines(string path, string what)
        {
            if (!File.Exists(path)) return new string[0];
            try
            {
                return File.ReadAllLines(path);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not load {what}: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"No permission to read {what}: {ex.Message}");
            }
            return new string[0];
        }

        private static string Clean(string text)
        {
            return text.Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        }
    }
}
