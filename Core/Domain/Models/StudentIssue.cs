namespace Domain.Models
{
    public class StudentIssue : BaseEntity<int>
    {
        public string IssueType { get; set; } = string.Empty;
        public string Describtion { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }


        // Admin    <Manager>   StudentIssueSubmittion
        public int? AdminId { get; set; }    //FK 
        public User? Admin { get; set; }


        // User    <Submitte>   StudentIssueSubmittion
        public int UserId { get; set; }   //FK
        public User User { get; set; } = null!;

    }
}
