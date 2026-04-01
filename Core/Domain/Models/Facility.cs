namespace Domain.Models
{
    public class Facility : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        // Facility - Lab_Facility
        public ICollection<Lab_Facility_Table> Lab_Facilities { get; set; } = new List<Lab_Facility_Table>();
    }
}
