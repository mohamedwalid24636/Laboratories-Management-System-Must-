using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class TimeSlot : BaseEntity<int>
    {
        public int StartTime { get; set; }
        public int EndTime { get; set; }


        // TimeSlot <Has> Appointment_TimeSlot_Table
        [InverseProperty(nameof(AppointmentTimeSlot.TimeSlot))]
        public ICollection<AppointmentTimeSlot> AppointmentTimeSlots { get; set; } = new List<AppointmentTimeSlot>();

    }
}
