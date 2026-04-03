using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Hardware
{
    public class HardwareDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}