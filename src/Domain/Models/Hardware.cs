using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Hardware : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
        public HardwareStatus Status { get; set; } = HardwareStatus.Available;

        [InverseProperty(nameof(LabHardware.Hardware))]
        public ICollection<LabHardware> LabHardwares { get; set; } = new List<LabHardware>();
    }
}
