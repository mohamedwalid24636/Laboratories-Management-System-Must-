namespace Domain.Models
{
    public class StudentIssue : BaseEntity<int>
    {
        public IssueType? IssueType;
        public string Describtion { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }


        // User    <Submitte>   StudentIssueSubmittion
        public int UserId { get; set; }   //FK
        public User User { get; set; } = null!;

    }
}
