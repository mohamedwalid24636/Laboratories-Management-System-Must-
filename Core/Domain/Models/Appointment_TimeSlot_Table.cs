using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Appointment_TimeSlot_Table
    {
        // TimeSlot <Has> Appointment_TimeSlot_Table
        public int TimeSlotId { get; set; }   //FK
        public TimeSlot TimeSlot { get; set; } = null!;


        // Appointment <Has> Appointment_TimeSlot_Table

        public int AppointmentId { get; set; }   // FK 
        public Appointment Appointment { get; set; } = null!;
    }
}

