using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Device_Software_Table
    {
        // Device - Device_Software 
        public int DeviceId { get; set; }
        public Device Device { get; set; } = null!;



        // Software - Device_Software 
        public int SoftwareId { get; set; }
        public Software Software { get; set; } = null!;
    }
}
