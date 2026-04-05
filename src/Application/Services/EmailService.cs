using Application.Interfaces.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendWelcomeEmailAsync(string email, string name)
        {
            var subject = "Welcome to MUST Labs!";
            var body = $"Hello {name},\n\nWelcome to the MUST Laboratories Management System! Your account has been successfully created.\n\nBest Regards,\nMUST Labs Team";
            await SendEmailAsync(email, subject, body);
        }

        public async Task SendInstructorSetupEmailAsync(string email, string name, string resetToken)
        {
            // The URL should point to your front-end reset password page
            var resetLink = $"{_config["AppUrl"]}/reset-password?token={resetToken}&email={email}";
            
            var subject = "Set Up Your MUST Labs Instructor Account";
            var body = $"Hello {name},\n\nAn administrator has created an instructor account for you. Please set your password by clicking the following link:\n{resetLink}\n\nThis link will expire in 24 hours.\n\nBest Regards,\nMUST Labs Team";
            
            await SendEmailAsync(email, subject, body);
        }

        public async Task SendOtpEmailAsync(string email, string name, string otp)
        {
            var subject = "Your MUST Labs Verification Code";
            var body = $"Hello {name},\n\nYour One-Time Password (OTP) for registration is: {otp}\n\nThis code will expire in 10 minutes.\n\nBest Regards,\nMUST Labs Team";
            await SendEmailAsync(email, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_config["EmailSettings:FromEmail"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { TextBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_config["EmailSettings:SmtpHost"], int.Parse(_config["EmailSettings:SmtpPort"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_config["EmailSettings:SmtpUser"], _config["EmailSettings:SmtpPass"]);
            
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}