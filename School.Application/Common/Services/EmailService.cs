using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using School.Application.Common.Interfaces;

namespace School.Application.Common.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            var smtp = _configuration.GetSection("Email:Smtp");

            var client = new SmtpClient
            {
                Host = smtp["Host"]!,
                Port = int.Parse(smtp["Port"]!),
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    smtp["Username"],
                    smtp["Password"]
                )
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_configuration["Email:From"]!),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);

            await client.SendMailAsync(mail);
        }
    }
}