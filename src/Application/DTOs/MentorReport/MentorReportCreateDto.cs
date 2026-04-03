using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.MentorReport
{
    public class MentorReportCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string State { get; set; } = string.Empty;

        [MaxLength(500)]
        public string RequiredSoftWare { get; set; } = string.Empty;

        [MaxLength(500)]
        public string RequiredHardWare { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int? AdminId { get; set; }

        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }
    }
}