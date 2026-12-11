using System;
using System.Collections.Generic;
using System.Linq;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class ReportManager
    {
        private List<Report> reports = new List<Report>();
        private int nextReportId = 1;
        private FileHandler fileHandler;

        public ReportManager(FileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
        }

        public void Load()
        {
            reports = fileHandler.LoadReports();
            nextReportId = reports.Count == 0 ? 1 : reports.Max(r => r.ReportId) + 1;
        }

        public int GenerateReportId()
        {
            return nextReportId++;
        }

        public void AddReport(Report r)
        {
            reports.Add(r);
            SaveChanges();
        }

        public void SaveChanges()
        {
            fileHandler.SaveReports(reports);
        }

        public void ClearAll()
        {
            reports.Clear();
            nextReportId = 1;
            SaveChanges();
        }

        public List<Report> GetAll()
        {
            return reports.OrderByDescending(r => r.OccurredAt).ToList();
        }

        public List<Report> GetReportsByReporter(int reporterId)
        {
            return reports.Where(r => r.ReporterId == reporterId)
                          .OrderByDescending(r => r.OccurredAt).ToList();
        }

        public List<Report> GetPendingReports()
        {
            return reports.Where(r => r.Status == ReportStatus.Submitted
                                   || r.Status == ReportStatus.UnderReview)
                          .OrderBy(r => r.OccurredAt).ToList();
        }

        public List<Report> GetByBarangay(string barangay)
        {
            return reports.Where(r => string.Equals(r.Barangay, barangay, StringComparison.OrdinalIgnoreCase))
                          .OrderByDescending(r => r.OccurredAt).ToList();
        }

        public List<Report> GetByStatus(ReportStatus status)
        {
            return reports.Where(r => r.Status == status)
                          .OrderByDescending(r => r.OccurredAt).ToList();
        }

        public List<Report> GetByPlate(string plate)
        {
            string key = Report.MakePlateKey(plate);
            return reports.Where(r => r.PlateKey == key)
                          .OrderByDescending(r => r.OccurredAt).ToList();
        }

        public Report? FindById(int id)
        {
            return reports.FirstOrDefault(r => r.ReportId == id);
        }
    }
}
