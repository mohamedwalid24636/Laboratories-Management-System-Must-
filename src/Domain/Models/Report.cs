using Domain.Enums;

namespace Domain.Models
{
    public class Report : BaseEntity<int>
    {
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public ReportStatus Status { get; set; } = ReportStatus.Open;
        public ReportType Type { get; set; } = ReportType.Software;

        public DateTime Date { get; set; } = DateTime.Now;
        // User <Make> Reports
        public int UserId { get; set; }    //FK
        public User User { get; set; } = null!;
        // Device <Has> Reports
        public int DeviceId { get; set; }    //FK
        public Device Device { get; set; } = null!;
        // Lab <Has> Reports
        public int LabId { get; set; }    //FK
        public Lab Lab { get; set; } = null!;
    }
}
