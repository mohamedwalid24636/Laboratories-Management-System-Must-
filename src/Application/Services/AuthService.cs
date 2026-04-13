using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Enums;
using Domain.Models;
using System.Security.Claims;
using BCrypt.Net;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenProvider _tokenProvider;
        private readonly IEmailService _emailService;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            ITokenProvider tokenProvider,
            IEmailService emailService)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _tokenProvider = tokenProvider;
            _emailService = emailService;
        }

        public async Task<TokenResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailOrUserNameAsync(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;
            if (!user.IsEmailVerified)
                return null; // Require verified email for students

            return await GenerateAuthTokensAsync(user);
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return false;

            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            var role = ResolveRoleFromEmail(dto.Email);

            // If user already exists and is verified, abort
            if (existingUser != null && existingUser.IsEmailVerified)
                return false;

            // Generate 6 digit OTP
            var otp = new Random().Next(100000, 999999).ToString();

            if (existingUser != null && !existingUser.IsEmailVerified)
            {
                // Update existing unverified user with new OTP
                existingUser.VerificationOtp = otp;
                existingUser.OtpExpiryTime = DateTime.UtcNow.AddMinutes(10);
                existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                existingUser.Role = role;

                _userRepository.Update(existingUser);
                await _userRepository.SaveChangesAsync();

                await _emailService.SendOtpEmailAsync(existingUser.Email, existingUser.Name, otp);
                return true;
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                UserName = BuildUserName(dto.Email),
                Role = role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsEmailVerified = false,
                VerificationOtp = otp,
                OtpExpiryTime = DateTime.UtcNow.AddMinutes(10)
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            await _emailService.SendOtpEmailAsync(user.Email, user.Name, otp);
            return true;
        }

        public async Task<bool> VerifyStudentOtpAsync(VerifyOtpDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null || user.IsEmailVerified)
                return false;

            if (user.VerificationOtp != dto.Otp || user.OtpExpiryTime < DateTime.UtcNow)
                return false;

            user.IsEmailVerified = true;
            user.VerificationOtp = null;
            user.OtpExpiryTime = null;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            await _emailService.SendWelcomeEmailAsync(user.Email, user.Name);
            return true;
        }

        public async Task<bool> CreateInstructorAsync(CreateInstructorDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                return false;

            var resetToken = Guid.NewGuid().ToString();

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                UserName = BuildUserName(dto.Email),
                Role = UserRole.Instructor,
                PasswordHash = "", // Not set yet
                PasswordResetToken = resetToken,
                PasswordResetTokenExpires = DateTime.UtcNow.AddHours(24)
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            await _emailService.SendInstructorSetupEmailAsync(user.Email, user.Name, resetToken);
            return true;
        }

        public async Task<bool> SetInstructorPasswordAsync(SetPasswordDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null || user.PasswordResetToken != dto.Token || user.PasswordResetTokenExpires <= DateTime.UtcNow)
                return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpires = null;
            // Instructors are verified automatically once they set the password via Admin invite link
            user.IsEmailVerified = true;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
            return true;
        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenDto dto)
        {
            var principal = _tokenProvider.GetPrincipalFromExpiredToken(dto.AccessToken);
            if (principal == null)
                return null;

            var emailClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email);
            var email = emailClaim?.Value;
            if (string.IsNullOrEmpty(email))
                return null;

            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
                return null;

            var refreshToken = await _refreshTokenRepository.GetByTokenForUserAsync(dto.RefreshToken, user.Id);

            if (refreshToken == null || refreshToken.IsUsed || refreshToken.IsRevoked || refreshToken.ExpiryDate <= DateTime.UtcNow)
                return null;

            // Mark old token as used
            refreshToken.IsUsed = true;
            _refreshTokenRepository.Update(refreshToken);

            // Note: Since DB tracks entities, changes are pending

            return await GenerateAuthTokensAsync(user);
        }

        public async Task<bool> RevokeRefreshTokenAsync(string token)
        {
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(token);

            if (refreshToken == null) return false;

            refreshToken.IsRevoked = true;
            _refreshTokenRepository.Update(refreshToken);
            await _refreshTokenRepository.SaveChangesAsync();

            return true;
        }

        private async Task<TokenResponseDto> GenerateAuthTokensAsync(User user)
        {
            string jwtId;
            var accessToken = _tokenProvider.GenerateAccessToken(user, out jwtId);
            var refreshTokenStr = _tokenProvider.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenStr,
                JwtId = jwtId,
                UserId = user.Id,
                AddedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddMonths(1),
                IsUsed = false,
                IsRevoked = false
            };

            await _refreshTokenRepository.AddAsync(refreshToken);
            await _refreshTokenRepository.SaveChangesAsync();

            return new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenStr,
                UserRole = user.Role.ToString()
            };
        }

        private static string BuildUserName(string email)
        {
            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email[..atIndex] : email;
        }

        private static UserRole ResolveRoleFromEmail(string email)
        {
            var trimmedEmail = email.Trim();
            if (trimmedEmail.Length == 0)
                return UserRole.Instructor;

            return char.IsDigit(trimmedEmail[0]) ? UserRole.Student : UserRole.Instructor;
        }
    }
}