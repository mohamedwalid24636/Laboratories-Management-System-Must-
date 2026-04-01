using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Software : BaseEntity<int>
    {
        public string? jsonresponse { get; set; }


        // Admin   <Manage>   Software 
        public int? AdminId { get; set; }
        public User? Admin { get; set; }

        // Software - Device Software 
        [InverseProperty(nameof(Device_Software_Table.Software))]
        public ICollection<Device_Software_Table> Device_Softwares { get; set; } = new List<Device_Software_Table>();
    }
}
