namespace Domain.Models
{
    public class MentorReport : BaseEntity<int>
    {
        public string State { get; set; } = string.Empty;
        public string RequiredSoftWare { get; set; } = string.Empty;
        public string RequiredHardWare { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }



        // Admin     <Manage>      MentorReport
        public int? AdminId { get; set; }     //FK
        public User? Admin { get; set; }

        // Teatcher    <Submite>     MentorReport 

        public int TeatcherId { get; set; }     //FK                   If Fk => Non-Nullable    -> OnDelede.CaseCade
                                                //If FK => Nullable        -> OnDelete.NoAction
        public User Teatcher { get; set; } = null!;
    }
}
