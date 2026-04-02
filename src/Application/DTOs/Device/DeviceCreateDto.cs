using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Shared
{
    public class DeviceCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;

        [Range(1, int.MaxValue)]
        public int LabId { get; set; }
    }
}