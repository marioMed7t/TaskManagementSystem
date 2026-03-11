using System.Net;
using System.Net.Mail;

namespace TaskManagementSystem.Services
{

    public class EmailService
    {
        private readonly IConfiguration config;

        public EmailService(IConfiguration config)
        {
            this.config = config;
        }

        public async Task SendEmail(string toEmail, string subject, string body)
        {
            var email = config["EmailSettings:Email"];
            var password = config["EmailSettings:Password"];

            var smtp = new SmtpClient(config["EmailSettings:Host"])
            {
                Port = int.Parse(config["EmailSettings:Port"]),
                Credentials = new NetworkCredential(email, password),
                EnableSsl = true
            };

            var message = new MailMessage
            {
                From = new MailAddress(email, "Task Management"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(toEmail);
            await smtp.SendMailAsync(message);
        }
    }
}
