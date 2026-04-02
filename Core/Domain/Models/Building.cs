using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Building : BaseEntity<int>
    {
        public string Location { get; set; } = string.Empty;
        public string LabNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FloorDistribution { get; set; } = string.Empty;

        // Building <Has>  Labs 
        [InverseProperty(nameof(Lab.Building))]
        public ICollection<Lab> labs { get; set; } = new List<Lab>();
    }
}
