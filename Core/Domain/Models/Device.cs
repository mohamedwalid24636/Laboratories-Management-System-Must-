using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Device : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public DeviceStatus Status { get; set; } = DeviceStatus.Available;



        // Admin   <Manage>  Devices
        public int? AdminId { get; set; }    //FK
        public User? Admin { get; set; }



        // Lab <Has>  Devices 
        public int LabId { get; set; }   //FK
        public Lab Lab { get; set; } = null!;


        // Device -   Device_Hardware   -  Hardware 
        [InverseProperty(nameof(Device_Hardware_Table.Device))]
        public ICollection<Device_Hardware_Table> Device_Hardwares { get; set; } = new List<Device_Hardware_Table>();



        // Device - Device_Software 
        [InverseProperty(nameof(Device_Software_Table.Device))]
        public ICollection<Device_Software_Table> Device_Softwares { get; set; } = new List<Device_Software_Table>();


    }
}
