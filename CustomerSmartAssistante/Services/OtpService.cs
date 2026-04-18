using CustomerSmartAssistante.IServices;
using CustomerSmartAssistante.Models.DbContext;
using CustomerSmartAssistante.Models.User;
using Microsoft.EntityFrameworkCore;

namespace CustomerSmartAssistante.Services
{
    public class OtpService : IOtpService
    {
        private readonly UserDbContext _context;
        private readonly ILogger<OtpService> _logger;
        private const int OTP_EXPIRY_MINUTES = 3;

        public OtpService(UserDbContext context, ILogger<OtpService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<OtpRecord> GenerateOtpAsync(string phoneNumber, string email)
        {
            try
            {
                // Invalidate any existing OTPs for this phone number
                var existingOtps = await _context.OtpRecords
                    .Where(o => o.PhoneNumber == phoneNumber && !o.IsUsed)
                    .ToListAsync();

                foreach (var otp in existingOtps)
                {
                    otp.IsUsed = true;
                }

                // Generate random 6-digit OTP
                var random = new Random();
                var otpCode = random.Next(100000, 999999).ToString();

                var otpRecord = new OtpRecord
                {
                    PhoneNumber = phoneNumber,
                    Email = email,
                    OtpCode = otpCode,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES),
                    IsUsed = false
                };

                _context.OtpRecords.Add(otpRecord);
                await _context.SaveChangesAsync();

                _logger.LogInformation("OTP generated for phone: {PhoneNumber}", phoneNumber);
                return otpRecord;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating OTP for phone: {PhoneNumber}", phoneNumber);
                throw;
            }
        }

        public async Task<bool> VerifyOtpAsync(string phoneNumber, string otpCode)
        {
            try
            {
                var otpRecord = await _context.OtpRecords
                    .FirstOrDefaultAsync(o => o.PhoneNumber == phoneNumber 
                        && o.OtpCode == otpCode 
                        && !o.IsUsed);

                if (otpRecord == null)
                {
                    _logger.LogWarning("OTP verification failed: Invalid OTP for phone: {PhoneNumber}", phoneNumber);
                    return false;
                }

                if (otpRecord.IsExpired)
                {
                    _logger.LogWarning("OTP verification failed: Expired OTP for phone: {PhoneNumber}", phoneNumber);
                    return false;
                }

                // Mark OTP as used
                otpRecord.IsUsed = true;
                await _context.SaveChangesAsync();

                _logger.LogInformation("OTP verified successfully for phone: {PhoneNumber}", phoneNumber);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying OTP for phone: {PhoneNumber}", phoneNumber);
                return false;
            }
        }

        public async Task CleanupExpiredOtpsAsync()
        {
            try
            {
                var expiredOtps = await _context.OtpRecords
                    .Where(o => o.ExpiresAt < DateTime.UtcNow)
                    .ToListAsync();

                if (expiredOtps.Any())
                {
                    _context.OtpRecords.RemoveRange(expiredOtps);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Cleaned up {Count} expired OTPs", expiredOtps.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired OTPs");
            }
        }
    }
}