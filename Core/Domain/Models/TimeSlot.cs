using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class TimeSlot : BaseEntity<int>
    {
        public int StartTime { get; set; }
        public int EndTime { get; set; }


        // TimeSlot <Has> Appointment_TimeSlot_Table
        [InverseProperty(nameof(Appointment_TimeSlot_Table.TimeSlot))]
        public ICollection<Appointment_TimeSlot_Table> Appointment_TimeSlots { get; set; } = new List<Appointment_TimeSlot_Table>();

    }
}
