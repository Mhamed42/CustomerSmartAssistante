using CustomerSmartAssistante.Models.User;

namespace CustomerSmartAssistante.IServices
{
    public interface IOtpService
    {
        Task<OtpRecord> GenerateOtpAsync(string phoneNumber, string email);
        Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode);
        Task CleanupExpiredOtpsAsync();
    }

}
