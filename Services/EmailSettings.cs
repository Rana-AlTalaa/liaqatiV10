namespace liaqatiV10.Services
{
    public class EmailSettings
    {
        public string EmailId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public bool UseSSL { get; set; }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(Host) &&
            Port > 0 &&
            !string.IsNullOrWhiteSpace(EmailId);
    }
}
