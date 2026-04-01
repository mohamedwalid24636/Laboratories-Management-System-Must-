using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Appiontment : BaseEntity<int>
    {

        public DateTime Date { get; set; }
        public string State { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public DateTime ReservationDate { get; set; }

        // Teacher <Reserve> Appointments  
        public int? TeacherId { get; set; }   //FK
        public User? Teacher { get; set; }


        // Lab <Has>  Appionments 
        public int LabId { get; set; }    //FK
        public Lab Lab { get; set; } = null!;


        // Appiontmetn <Has>  Appiontment_TimeSlot_Table
        [InverseProperty(nameof(Appointment_TimeSlote_Table.Appointment))]
        public ICollection<Appointment_TimeSlote_Table> appointment_TimeSlote_Table { get; set; } = new List<Appointment_TimeSlote_Table>();
    }
}
