using Domain.Models;
using System.Security.Claims;

namespace Application.Interfaces.Services
{
    public interface ITokenProvider
    {
        string GenerateAccessToken(User user, out string jwtId);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}