using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class TimeSlot : BaseEntity<int>
    {
        public int start_time;
        public int EndTime;


        //Admin    <Manage>   TimeSlot
        public int? AdminId {  get; set; }
        public User Admin {  get; set; }




        // TimeSlote <Has>  Appiontment_TimeSlot_Table
        [InverseProperty(nameof(Appointment_TimeSlote_Table.TimeSlote))] 
        public ICollection<Appointment_TimeSlote_Table>? Appointment_TimeSlotes { get; set; }
       
    }
}
