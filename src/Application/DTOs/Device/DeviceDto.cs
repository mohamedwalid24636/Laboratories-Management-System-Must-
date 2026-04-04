using System.ComponentModel.DataAnnotations;
using Domain.Enums;
using Application.DTOs.Software;
using Application.DTOs.Hardware;

namespace Application.DTOs.Device
{
    public class DeviceDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Note { get; set; } = string.Empty;

        [Required]
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;

        [Range(1, int.MaxValue)]
        public int LabId { get; set; }

        public ICollection<SoftwareDto> Softwares { get; set; } = new List<SoftwareDto>();

        public ICollection<HardwareDto> Hardwares { get; set; } = new List<HardwareDto>();
    }
}