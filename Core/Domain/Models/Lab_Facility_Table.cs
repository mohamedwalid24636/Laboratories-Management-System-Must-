namespace Domain.Models
{
    public class Lab_Facility_Table
    {
        public int LabId { get; set; }
        public Lab Lab { get; set; } = null!;

        public int FacilityId { get; set; }
        public Facility Facility { get; set; } = null!;
    }
}
