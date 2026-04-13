using Application.DTOs.Device;
using Application.DTOs.Equipment;
using Application.DTOs.Facility;
using Application.DTOs.Hardware;
using Application.DTOs.Software;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lab
{
    public class LabDto
    {
        public int Id { get; set; }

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

        public string BuildingName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int DevicesCount { get; set; }

        public ICollection<DeviceDto> Devices { get; set; } = new List<DeviceDto>();

        public ICollection<SoftwareDto> Softwares { get; set; } = new List<SoftwareDto>();

        public ICollection<HardwareDto> Hardwares { get; set; } = new List<HardwareDto>();

        public ICollection<EquipmentDto> Equipments { get; set; } = new List<EquipmentDto>();

        public ICollection<FacilityDto> Facilities { get; set; } = new List<FacilityDto>();

        public ICollection<string> ImageUrls { get; set; } = new List<string>();
    }
}