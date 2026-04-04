using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Device : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;


        // Lab <Has>  Devices 
        public int LabId { get; set; }   //FK
        public Lab Lab { get; set; } = null!;


        // Device -   Device_Hardware   -  Hardware 
        [InverseProperty(nameof(DeviceHardware.Device))]
        public ICollection<DeviceHardware> DeviceHardwares { get; set; } = new List<DeviceHardware>();



        // Device - Device_Software 
        [InverseProperty(nameof(DeviceSoftware.Device))]
        public ICollection<DeviceSoftware> DeviceSoftwares { get; set; } = new List<DeviceSoftware>();


    }
}
