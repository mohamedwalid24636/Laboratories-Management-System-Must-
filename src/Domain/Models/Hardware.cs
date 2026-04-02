using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Hardware : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        [InverseProperty(nameof(DeviceHardware.Hardware))]
        public ICollection<DeviceHardware> DeviceHardwares { get; set; } = new List<DeviceHardware>();
    }
}
