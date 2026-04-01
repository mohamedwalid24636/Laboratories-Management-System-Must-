using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Appointment_TimeSlote_Table
    {
        //public int AppointmentID { get; set; }     //FK
        //public int TimeSloteID { get; set; }       //FK     PK


        // TimeSlote <Has>  Appiontment_TimeSlot_Table

        [Key]
        [ForeignKey("TimeSlote")]
        public int TimeSloteId { get; set; }   //FK
        public TimeSlot TimeSlote { get; set; }


        // Appiontment <Has>  Appiontment_TimeSlot_Table

        public int AppointmentId { get; set; }   // FK 
        public Appiontment Appointment { get; set; }
    }
}


// هنا معترضش علي ال "Two Fk OnDelete.Casecade"   => عشان كل علاقه فيهم بتربط بجذول مختلف 
 