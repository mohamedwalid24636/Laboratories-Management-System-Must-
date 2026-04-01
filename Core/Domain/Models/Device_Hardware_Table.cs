using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Device_Hardware_Table
    {
        public int DeviceId { get; set; }        //FK                 PK
        public int HardwareId { get; set; }      //FK                 pk

        public Device Device { get; set; } = null!;
        public Hardware Hardware { get; set; } = null!;
    }
}
