using System;
using System.Text;
using System.Text.RegularExpressions;
using Traffic_Violation_Reporting_System;

namespace TrafficViolationReporting
{
    public class Report
    {
        private int reportId;
        private int reporterId;
        private string violationType;
        private string plateNumber;
        private string vehicleType;
        private string barangay;
        private string location;
        private DateTime dateTime;
        private string description;
        private ReportStatus status;
        private string remarks;
        private string reviewedBy;

        private decimal fineAmount;
        private bool finePaid;
        private DateTime? paidOn;
        private string receiptNumber;
        private string collectedBy;

        public int ReportId => reportId;
        public int ReporterId => reporterId;
        public string ViolationType => violationType;
        public string PlateNumber => plateNumber;
        public string VehicleType => vehicleType;
        public string Barangay => barangay;
        public string Location => location;
        public DateTime OccurredAt => dateTime;
        public string Description => description;
        public ReportStatus Status => status;
        public string Remarks => remarks;
        public string ReviewedBy => reviewedBy;

        public decimal FineAmount => fineAmount;
        public bool FinePaid => finePaid;
        public DateTime? PaidOn => paidOn;
        public string ReceiptNumber => receiptNumber;
        public string CollectedBy => collectedBy;

        public bool HasUnpaidFine => fineAmount > 0 && !finePaid;

        public string PlateKey => MakePlateKey(plateNumber);

        public Report(int reportId, int reporterId, string violationType, string plateNumber,
                      string vehicleType, string barangay, string location, DateTime dateTime,
                      string description)
            : this(reportId, reporterId, violationType, plateNumber, vehicleType, barangay,
                   location, dateTime, description, ReportStatus.Submitted, "", "")
        {
        }

        public Report(int reportId, int reporterId, string violationType, string plateNumber,
                      string vehicleType, string barangay, string location, DateTime dateTime,
                      string description, ReportStatus status, string remarks, string reviewedBy,
                      decimal fineAmount = 0m, bool finePaid = false, DateTime? paidOn = null,
                      string receiptNumber = "", string collectedBy = "")
        {
            this.reportId = reportId;
            this.reporterId = reporterId;
            this.violationType = violationType.Trim();
            this.plateNumber = plateNumber.Trim().ToUpper();
            this.vehicleType = vehicleType.Trim();
            this.barangay = barangay.Trim();
            this.location = location.Trim();
            this.dateTime = dateTime;
            this.description = description.Trim();
            this.status = status;
            this.remarks = remarks.Trim();
            this.reviewedBy = reviewedBy.Trim();
            this.fineAmount = fineAmount;
            this.finePaid = finePaid;
            this.paidOn = paidOn;
            this.receiptNumber = receiptNumber.Trim();
            this.collectedBy = collectedBy.Trim();
        }

        public static string MakePlateKey(string plate)
        {
            return plate.Trim().ToUpper().Replace(" ", "").Replace("-", "");
        }

        public static bool IsValidPlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return false;
            return Regex.IsMatch(plate.Trim().ToUpper(), @"^[A-Z0-9]{2,4}[ -]?[A-Z0-9]{2,4}$");
        }

        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(violationType)) return false;
            if (string.IsNullOrWhiteSpace(vehicleType)) return false;
            if (string.IsNullOrWhiteSpace(location)) return false;
            if (string.IsNullOrWhiteSpace(description)) return false;
            if (!IsValidPlate(plateNumber)) return false;
            if (BarangayList.DistrictOf(barangay) == "Unknown") return false;
            if (dateTime > DateTime.Now) return false;
            return true;
        }

        public void UpdateStatus(ReportStatus newStatus, string newRemarks, string officerName)
        {
            status = newStatus;
            if (!string.IsNullOrWhiteSpace(newRemarks)) remarks = newRemarks.Trim();
            if (!string.IsNullOrWhiteSpace(officerName)) reviewedBy = officerName.Trim();
        }

        public void AssessFine(decimal amount)
        {
            fineAmount = amount;
            finePaid = false;
            paidOn = null;
            receiptNumber = "";
            collectedBy = "";
        }

        public void MarkPaid(DateTime when, string receipt, string collector)
        {
            if (!HasUnpaidFine) return;
            finePaid = true;
            paidOn = when;
            receiptNumber = receipt;
            collectedBy = collector;
        }

        private string FineText()
        {
            if (fineAmount <= 0) return "(no fine)";
            if (finePaid) return $"PHP {fineAmount:N2} - PAID on {paidOn:yyyy-MM-dd HH:mm} (receipt {receiptNumber})";
            return $"PHP {fineAmount:N2} - UNPAID";
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"  Report ID    : {reportId}");
            sb.AppendLine($"  Status       : {status}");
            sb.AppendLine($"  Violation    : {violationType}");
            sb.AppendLine($"  Plate Number : {plateNumber}");
            sb.AppendLine($"  Vehicle Type : {vehicleType}");
            sb.AppendLine($"  Barangay     : {barangay} ({BarangayList.DistrictOf(barangay)} District)");
            sb.AppendLine($"  Location     : {location}");
            sb.AppendLine($"  Date & Time  : {dateTime:yyyy-MM-dd HH:mm}");
            sb.AppendLine($"  Description  : {description}");
            sb.AppendLine($"  Reviewed by  : {(reviewedBy == "" ? "(not yet reviewed)" : reviewedBy)}");
            sb.AppendLine($"  Fine         : {FineText()}");
            sb.Append($"  Remarks      : {(remarks == "" ? "(none yet)" : remarks)}");
            return sb.ToString();
        }
    }
}
