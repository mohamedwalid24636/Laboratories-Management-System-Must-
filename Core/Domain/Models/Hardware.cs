using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Hardware : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;


        // User    <Manager>   StudentIssueSubmittion
        public int? AdminId { get; set; }    // FK
        public User? Admin { get; set; }

        [InverseProperty(nameof(Device_Hardware_Table.Hardware))]
        public ICollection<Device_Hardware_Table> Device_Hardwares { get; set; } = new List<Device_Hardware_Table>();
    }
}
