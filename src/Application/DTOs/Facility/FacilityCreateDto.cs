using System.ComponentModel.DataAnnotations;

namespace Shared
{
    public class FacilityCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}