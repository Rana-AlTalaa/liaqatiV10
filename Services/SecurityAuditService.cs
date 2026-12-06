namespace liaqatiV10.Services
{
    /// <summary>
    /// سجل تدقيق أمني لأحداث المصادقة الحساسة (دخول، كلمة مرور، تحقق بخطوتين).
    /// يكتب في ILogger (فئة Audit) وفي ملف يومي تحت Logs/security-audit-*.log.
    /// لا يُسجّل كلمات المرور ولا رموز التحقق، والبريد يُقنَّع لتقليل البيانات الشخصية.
    /// </summary>
    public class SecurityAuditService
    {
        private static readonly object FileLock = new();

        private readonly ILogger<SecurityAuditService> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SecurityAuditService(
            ILogger<SecurityAuditService> logger,
            IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>تسجيل حدث أمني. Outcome: Success / Fail / Locked / Info</summary>
        public void Write(string action, string outcome, string? userId = null, string? email = null, string? details = null)
        {
            var context = _httpContextAccessor.HttpContext;
            var ip = context?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var userAgent = context?.Request.Headers.UserAgent.ToString();
            var maskedEmail = MaskEmail(email);

            _logger.LogInformation(
                "Audit {Action} {Outcome} user={UserId} email={Email} ip={Ip} details={Details}",
                action, outcome, userId ?? "-", maskedEmail ?? "-", ip, details ?? "-");

            if (string.IsNullOrWhiteSpace(userAgent))
            {
                userAgent = "-";
            }

            var line = string.Join('|',
                DateTimeOffset.UtcNow.ToString("O"),
                action,
                outcome,
                userId ?? "-",
                maskedEmail ?? "-",
                ip,
                details ?? "-",
                userAgent.Length > 200 ? userAgent[..200] : userAgent);

            try
            {
                var directory = Path.Combine(_env.ContentRootPath, "Logs");
                Directory.CreateDirectory(directory);
                var file = Path.Combine(directory, $"security-audit-{DateTime.UtcNow:yyyy-MM-dd}.log");
                lock (FileLock)
                {
                    File.AppendAllText(file, line + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                // السجل الأمني لا يجوز أن يُسقِط الطلب؛ نسجّل الفشل في سجل التطبيق فقط
                _logger.LogWarning(ex, "تعذّر كتابة ملف السجل الأمني.");
            }
        }

        private static string? MaskEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            var at = email.IndexOf('@');
            if (at <= 0)
            {
                return "***";
            }

            var first = email[0];
            return $"{first}***{email[at..]}";
        }
    }
}
