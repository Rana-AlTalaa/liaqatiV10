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
        private readonly EmailSettings _emailSettings;
        private readonly IHostEnvironment environment;
        private readonly ILogger<MyEmailService> _logger;

        public MyEmailService(EmailSettings? emailSetting, IHostEnvironment environment, ILogger<MyEmailService> logger)
        {
            _emailSettings = emailSetting ?? new EmailSettings();
            this.environment = environment;
            _logger = logger;
        }

        public async System.Threading.Tasks.Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            try
            {
                var backupDir = Path.Combine(environment.ContentRootPath, "TempEmails");
                // نضمن وجود مجلد النسخ الاحتياطية بدل الفشل الصامت (DirectoryNotFoundException)
                Directory.CreateDirectory(backupDir);

                string senderEmail = string.IsNullOrWhiteSpace(_emailSettings.EmailId)
                    ? "noreply@liaqati.local"
                    : _emailSettings.EmailId;
                string senderName = string.IsNullOrWhiteSpace(_emailSettings.Name)
                    ? "لياقتي"
                    : _emailSettings.Name;

                MimeMessage emailMessage = new();
                emailMessage.From.Add(new MailboxAddress(senderName, senderEmail));
                emailMessage.To.Add(new MailboxAddress(email, email));
                emailMessage.Subject = subject;

                BodyBuilder emailBodyBuilder = new() { HtmlBody = htmlMessage };
                emailMessage.Body = emailBodyBuilder.ToMessageBody();

                await SaveToPickupDirectory(emailMessage, backupDir);

                if (!_emailSettings.IsConfigured)
                {
                    _logger.LogInformation("لم تُضبط إعدادات خادم SMTP الحقيقية (Host/Port/EmailId) — تم حفظ نسخة البريد محلياً في TempEmails فقط.");
                    return;
                }

                using SmtpClient emailClient = new();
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

                if (!string.IsNullOrWhiteSpace(_emailSettings.Password))
                {
                    await emailClient.AuthenticateAsync(_emailSettings.EmailId, _emailSettings.Password);
                }

                await emailClient.SendAsync(emailMessage);
                await emailClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // لا نُعيد الرمي كي لا يتعطّل التسجيل عند فشل البريد، لكن نسجّل الخطأ بدل تجاهله صامتاً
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
