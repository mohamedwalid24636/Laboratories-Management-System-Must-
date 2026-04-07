namespace Domain.Models
{
    public class LabSoftware
    {
        public int LabId { get; set; }
        public int SoftwareId { get; set; }

        public Lab Lab { get; set; } = null!;
        public Software Software { get; set; } = null!;
    }
}
