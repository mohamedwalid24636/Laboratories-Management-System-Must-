using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Models
{
    public class User : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;

        // Auth Properties
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        // Password Reset / Account Creation
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpires { get; set; }

        // OTP Verification
        public string? VerificationOtp { get; set; }
        public DateTime? OtpExpiryTime { get; set; }
        public bool IsEmailVerified { get; set; }

        // Navigation Properties
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
