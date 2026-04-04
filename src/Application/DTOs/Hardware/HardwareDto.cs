using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Hardware
{
    public class HardwareDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Count { get; set; }

        [Required]
        public HardwareStatus Status { get; set; } = HardwareStatus.Available;
    }
}