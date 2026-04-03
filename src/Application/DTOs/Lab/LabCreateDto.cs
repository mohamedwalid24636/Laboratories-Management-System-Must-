using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Lab
{
    public class LabCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public int Floor { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }

        [Range(1, int.MaxValue)]
        public int BuildingId { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public ICollection<LabDeviceInputDto> Devices { get; set; } = new List<LabDeviceInputDto>();

        public ICollection<string> ImageUrls { get; set; } = new List<string>();

        public ICollection<int> FacilityIds { get; set; } = new List<int>();
    }

    public class LabDeviceInputDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;
    }
}