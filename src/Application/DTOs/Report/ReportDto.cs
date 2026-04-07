using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Report
{
    public class ReportDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        public ReportStatus Status { get; set; } = ReportStatus.Open;
        public ReportType Type { get; set; } = ReportType.Software;

        public DateTime Date { get; set; } = DateTime.Now;

        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Range(1, int.MaxValue)]
        public int DeviceId { get; set; }

        [Range(1, int.MaxValue)]
        public int LabId { get; set; }
    }
}