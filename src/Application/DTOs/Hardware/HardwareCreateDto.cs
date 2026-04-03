using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Hardware
{
    public class HardwareCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}