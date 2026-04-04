using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Device
{
    public class DeviceCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Note { get; set; } = string.Empty;

        [Required]
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;

        [Range(1, int.MaxValue)]
        public int LabId { get; set; }
    }
}