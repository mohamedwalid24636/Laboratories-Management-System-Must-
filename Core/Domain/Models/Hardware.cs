using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Hardware : BaseEntity<int>
    {
        public string Name { get; set; }


        // User    <Manager>   StudentIssueSubmittion
        public int? AdminId { get; set; }    // FK
        public User Admin {  get; set; }

        [InverseProperty(nameof(Device.Hardwares))]
        public ICollection<Device>? Devices { get; set; }
    }
}
