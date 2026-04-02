namespace Domain.Models
{
    public class Facility : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        // Facility - Lab_Facility
        public ICollection<LabFacility> LabFacilities { get; set; } = new List<LabFacility>();
    }
}
