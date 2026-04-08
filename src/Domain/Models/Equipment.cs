using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Equipment : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        [InverseProperty(nameof(LabEquipment.Equipment))]
        public ICollection<LabEquipment> LabEquipments { get; set; } = new List<LabEquipment>();
    }
}