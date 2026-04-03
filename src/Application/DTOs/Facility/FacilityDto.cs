using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Facility
{
    public class FacilityDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}