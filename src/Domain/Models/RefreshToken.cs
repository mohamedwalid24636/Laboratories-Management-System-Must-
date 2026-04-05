namespace Domain.Models
{
    public class RefreshToken : BaseEntity<int>
    {
        public string Token { get; set; } = string.Empty;
        public string JwtId { get; set; } = string.Empty;
        public bool IsUsed { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime AddedDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}