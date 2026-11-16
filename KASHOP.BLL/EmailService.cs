using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace KASHOP.BLL
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            using var client = new SmtpClient(_configuration["EmailSettings:Host"], int.Parse(_configuration["EmailSettings:Port"]))
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_configuration["EmailSettings:Email"], _configuration["EmailSettings:Password"])
            };

            using var message = new MailMessage(_configuration["EmailSettings:Email"], to, subject, htmlBody)
            {
                IsBodyHtml = true,
            };

            await client.SendMailAsync(message);
        }
    }
}
