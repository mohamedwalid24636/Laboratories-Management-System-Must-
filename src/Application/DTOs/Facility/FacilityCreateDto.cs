using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Facility
{
    public class FacilityCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}