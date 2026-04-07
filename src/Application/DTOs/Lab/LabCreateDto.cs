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

        public ICollection<int> SoftwareIds { get; set; } = new List<int>();

        public ICollection<LabSoftwareInputDto> Softwares { get; set; } = new List<LabSoftwareInputDto>();

        public ICollection<int> HardwareIds { get; set; } = new List<int>();

        public ICollection<LabHardwareInputDto> Hardwares { get; set; } = new List<LabHardwareInputDto>();

        public ICollection<string> ImageUrls { get; set; } = new List<string>();

        public ICollection<int> FacilityIds { get; set; } = new List<int>();

        public ICollection<LabFacilityInputDto> Facilities { get; set; } = new List<LabFacilityInputDto>();
    }

    public class LabDeviceInputDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Note { get; set; } = string.Empty;

        [Required]
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;
    }

    public class LabSoftwareInputDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }

    public class LabHardwareInputDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Count { get; set; }

        [Required]
        public HardwareStatus Status { get; set; } = HardwareStatus.Available;
    }

    public class LabFacilityInputDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
    }
}