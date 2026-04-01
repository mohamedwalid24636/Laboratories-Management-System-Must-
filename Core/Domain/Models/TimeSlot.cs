using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class TimeSlot : BaseEntity<int>
    {
        public int StartTime { get; set; }
        public int EndTime { get; set; }


        //Admin    <Manage>   TimeSlot
        public int? AdminId { get; set; }
        public User? Admin { get; set; }




        // TimeSlote <Has>  Appiontment_TimeSlot_Table
        [InverseProperty(nameof(Appointment_TimeSlote_Table.TimeSlote))]
        public ICollection<Appointment_TimeSlote_Table> Appointment_TimeSlotes { get; set; } = new List<Appointment_TimeSlote_Table>();

    }
}
