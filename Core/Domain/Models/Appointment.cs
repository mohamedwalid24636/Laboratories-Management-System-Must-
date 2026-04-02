using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Appointment : BaseEntity<int>
    {

        public DateTime Date { get; set; }
        public string State { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public DateTime ReservationDate { get; set; }

        // Teacher <Reserve> Appointments  
        public int? TeacherId { get; set; }   //FK
        public User? Teacher { get; set; }


        // Lab <Has> Appointments
        public int LabId { get; set; }    //FK
        public Lab Lab { get; set; } = null!;


        // Appointment <Has> Appointment_TimeSlot_Table
        [InverseProperty(nameof(Appointment_TimeSlot_Table.Appointment))]
        public ICollection<Appointment_TimeSlot_Table> AppointmentTimeSlots { get; set; } = new List<Appointment_TimeSlot_Table>();
    }
}
