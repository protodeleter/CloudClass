using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Threading.Tasks;

namespace AvaloniaApplication1.Services
{

    public class Mailer
    {
        public async Task<bool> SendEmailAsync(string toAddress, string subject, string bodyText)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Your App", "pavel.nsnv@gmail.com"));
            message.To.Add(new MailboxAddress("", toAddress));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = bodyText };

            using var client = new SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
            try
            {
                await client.AuthenticateAsync("pavel.nsnv@gmail.com", "haef xbbe joql ysqn");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);

                Logger.Log(e.Message);
                return false;
            }

        }
    }
}
