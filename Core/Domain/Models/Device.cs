using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Device : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Status { get; set; }



        // Admin   <Manage>  Devices
        public int? AdminId { get; set; }    //FK
        public User Admin {  get; set; }



        // Lab <Has>  Devices 
        public int LabId { get; set; }   //FK
        public Lab Lab { get; set; }


        // Device -   Device_Hardware   -  Hardware 

        [InverseProperty(nameof(Hardware.Devices))]
        public ICollection<Hardware>? Hardwares { get; set; }



        // Device - Device_Software 
        [InverseProperty(nameof(Device_Software_Table.Device))]
        public ICollection<Device_Software_Table>? Device_Softwares { get; set; } 


    }
}
