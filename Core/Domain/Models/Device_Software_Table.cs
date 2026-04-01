using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Device_Software_Table
    {
        //public int SoftwareId { get; set; }   //FK 
        //public int DeviceId { get; set; }   //FK         //PK


        // Device - Device_Software 
        [Key]
        [ForeignKey("Device")]
        public int DeviceId { get; set; }
        public Device Device { get; set; }



        // Software - Device_Software 
        
        public int SoftwareId { get; set; }
        public Software Software { get; set; }
    }
}
