namespace liaqatiV10.Services
{
    /// <summary>
    /// حجب نطاقات البريد المؤقتة/المهملة عند التسجيل (حسابات لا يمكن استعادتها لاحقاً
    /// وتُستخدم عادة للتسجيل الآلي). القائمة يدوية ومحدودة، وتُوسَّع حسب الحاجة.
    /// </summary>
    public static class DisposableEmailDomains
    {
        private static readonly HashSet<string> Blocked = new(StringComparer.OrdinalIgnoreCase)
        {
            "mailinator.com", "tempmail.com", "temp-mail.org", "10minutemail.com",
            "guerrillamail.com", "guerrillamail.net", "guerrillamail.org", "sharklasers.com",
            "yopmail.com", "trashmail.com", "getnada.com", "dispostable.com",
            "maildrop.cc", "throwawaymail.com", "tempr.email", "discard.email",
            "mailnesia.com", "fakeinbox.com", "mintemail.com", "spam4.me"
        };

        public static bool IsDisposable(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            var at = email.LastIndexOf('@');
            if (at < 0 || at == email.Length - 1)
            {
                return false;
            }

            var domain = email[(at + 1)..].Trim().TrimEnd('.');
            return Blocked.Contains(domain)
                   || Blocked.Any(d => domain.EndsWith("." + d, StringComparison.OrdinalIgnoreCase));
        }
    }
}
