using CustomerSmartAssistante.Models.User;

namespace CustomerSmartAssistante.IServices
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(ApplicationUser user);
        string GenerateRefreshToken();
        bool ValidateToken(string token);
    }
}