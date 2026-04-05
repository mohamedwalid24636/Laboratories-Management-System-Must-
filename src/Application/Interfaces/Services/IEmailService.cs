namespace Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string email, string name);
        Task SendInstructorSetupEmailAsync(string email, string name, string resetToken);
        Task SendOtpEmailAsync(string email, string name, string otp);
    }
}