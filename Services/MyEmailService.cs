using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MimeKit.IO;
using System.Security.Authentication;

namespace liaqatiV10.Services
{
    public class MyEmailService : IEmailSender
    {
        EmailSettings? _emailSettings = null;
        private readonly IHostEnvironment environment;
        private readonly ILogger<MyEmailService> _logger;

        public MyEmailService(EmailSettings emailSetting, IHostEnvironment environment, ILogger<MyEmailService> logger)
        {
            this._emailSettings = emailSetting;
            this.environment = environment;
            this._logger = logger;
        }
        public async System.Threading.Tasks.Task SendEmailAsync(string email, string subject, string htmlMessage)
        {

            try
            {
                var backupDir = Path.Combine(environment.ContentRootPath, "TempEmails");
                // نضمن وجود مجلد النسخ الاحتياطية بدل الفشل الصامت اولًا (DirectoryNotFoundException)
                Directory.CreateDirectory(backupDir);

                MimeMessage emailMessage = new();

                MailboxAddress emailFrom = new(_emailSettings.Name, _emailSettings.EmailId);
                emailMessage.From.Add(emailFrom);

                MailboxAddress emailTo = new("Customer", email);
                emailMessage.To.Add(emailTo);

                emailMessage.Subject = subject;

                BodyBuilder emailBodyBuilder = new BodyBuilder();
                emailBodyBuilder.HtmlBody = htmlMessage;
                emailMessage.Body = emailBodyBuilder.ToMessageBody();


                await SaveToPickupDirectory(emailMessage, backupDir);

                SmtpClient emailClient = new();

                if (_emailSettings.UseSSL)
                {
                    // TLS حديث فقط، مع الحفاظ على التحقق الافتراضي من الشهادة
                    emailClient.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13;

                    await emailClient.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.Auto);
                }
                else
                {
                    await emailClient.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.None);
                }

                emailClient.Authenticate(_emailSettings.EmailId, _emailSettings.Password);
                await emailClient.SendAsync(emailMessage);
                emailClient.Disconnect(true);
                emailClient.Dispose();

            }
            catch (Exception ex)
            {
                // لا نُعيد الرمي كي لا يتعطّل التسجيل عند فشل البريد، لكن نسجّل الخطأ بدل تجاهله صامتًا
                _logger.LogError(ex, "فشل إرسال بريد إلكتروني إلى {Email}", email);
            }
        }


        public static async Task SaveToPickupDirectory(MimeMessage message, string pickupDirectory)
        {
            do
            {
                var path = Path.Combine(pickupDirectory, Guid.NewGuid().ToString() + ".eml");
                Stream stream;

                try
                {
                    stream = File.Open(path, FileMode.CreateNew);
                }
                catch (IOException)
                {
                    if (File.Exists(path))
                        continue;
                    throw;
                }

                try
                {
                    using (stream)
                    {
                        using var filtered = new FilteredStream(stream);
                        filtered.Add(new SmtpDataFilter());

                        var options = FormatOptions.Default.Clone();
                        options.NewLineFormat = NewLineFormat.Dos;

                        await message.WriteToAsync(options, filtered);
                        await filtered.FlushAsync();
                        return;
                    }
                }
                catch
                {
                    File.Delete(path);
                    throw;
                }
            } while (true);
        }
    }
}
