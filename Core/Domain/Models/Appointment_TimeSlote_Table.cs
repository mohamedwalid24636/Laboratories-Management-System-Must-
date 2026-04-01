using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Appointment_TimeSlote_Table
    {
        // TimeSlote <Has>  Appiontment_TimeSlot_Table
        public int TimeSloteId { get; set; }   //FK
        public TimeSlot TimeSlote { get; set; } = null!;


        // Appiontment <Has>  Appiontment_TimeSlot_Table

        public int AppointmentId { get; set; }   // FK 
        public Appiontment Appointment { get; set; } = null!;
    }
}

