using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
   public class Appiontment : BaseEntity<int>
    {
   
        public DateTime Date { get; set; }
        public string State { get; set; }
        public string Purpose { get; set; }
        public DateTime ReservationDate { get; set; }

        // Teacher <Reserve> Appointments  
        public int? TeacherId { get; set; }   //FK
        public User Teacher { get; set; }


        // Lab <Has>  Appionments 
        public int LabId { get; set; }    //FK
        public Lab Lab { get; set; }


        // Appiontmetn <Has>  Appiontment_TimeSlot_Table
        [InverseProperty(nameof(Appointment_TimeSlote_Table.Appointment))]
        public ICollection<Appointment_TimeSlote_Table>? appointment_TimeSlote_Table { get; set; }
    }
}
