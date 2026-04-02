using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class BuildingDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LabNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string FloorDistribution { get; set; } = string.Empty;

        public int? AdminId { get; set; }
    }
}
