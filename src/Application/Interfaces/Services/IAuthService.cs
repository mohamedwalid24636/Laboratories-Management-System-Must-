using Application.DTOs.User;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> LoginAsync(LoginDto dto);
        Task<bool> RegisterStudentAsync(RegisterStudentDto dto);
        Task<bool> VerifyStudentOtpAsync(VerifyOtpDto dto);
        Task<bool> CreateInstructorAsync(CreateInstructorDto dto);
        Task<bool> SetInstructorPasswordAsync(SetPasswordDto dto);
        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenDto dto);
        Task<bool> RevokeRefreshTokenAsync(string token);
    }
}