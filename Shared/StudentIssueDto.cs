using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class StudentIssueDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string IssueType { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int? AdminId { get; set; }

        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
    }
}
