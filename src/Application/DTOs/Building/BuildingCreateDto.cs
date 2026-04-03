using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Building
{
    public class BuildingCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string FloorDistribution { get; set; } = string.Empty;
        public int NumberOfFloors { get; set; }
    }
}
