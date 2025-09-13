namespace SendEmailUsingMailKit.Services
{
    using MailKit.Net.Smtp;
    using MailKit.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Options;
    using MimeKit;
    using SendEmailUsingMailKit.Entities;
    using System.Threading.Tasks;

    namespace Tempest.Services
    {
        public interface IMailer
        {
            Task SendEmailAsync(string email, string subject, string body);
        }

        public class Mailer : IMailer
        {
            private readonly SmtpSettings _smtpSettings;
            private readonly IWebHostEnvironment _env;

            public Mailer(IOptions<SmtpSettings> smtpSettings, IWebHostEnvironment env)
            {
                _smtpSettings = smtpSettings.Value;
                _env = env;
            }

            

            public async Task SendEmailAsync(string toEmail, string subject, string body)
            {
                try
                {
                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress(_smtpSettings.SenderName, _smtpSettings.SenderEmail));
                    message.To.Add(MailboxAddress.Parse(toEmail));
                    message.Subject = subject;
                    message.Body = new TextPart("html")
                    {
                        Text = body
                    };

                    using (var client = new SmtpClient())
                    {
                       
                        await client.ConnectAsync(_smtpSettings.Server, _smtpSettings.Port, SecureSocketOptions.StartTls);
                        await client.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
                        await client.SendAsync(message);
                        await client.DisconnectAsync(true);
                    }
                }
                catch (Exception e)
                {
                    throw new InvalidOperationException(e.Message);
                }
            }
        }
    }
}
