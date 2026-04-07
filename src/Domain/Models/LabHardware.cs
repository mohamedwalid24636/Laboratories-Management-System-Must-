namespace Domain.Models
{
    public class LabHardware
    {
        public int LabId { get; set; }
        public int HardwareId { get; set; }

        public Lab Lab { get; set; } = null!;
        public Hardware Hardware { get; set; } = null!;
    }
}
