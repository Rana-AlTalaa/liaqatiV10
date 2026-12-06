using System.Security.Cryptography;

namespace liaqatiV10.Services
{
    /// <summary>
    /// مطابقة رموز TOTP (RFC 6238، SHA-1، 6 أرقام، خطوة 30 ثانية) مع خطوة الزمن المقابلة.
    /// تُستخدم لكشف إعادة استخدام الرمز نفسه، لأن Identity يتحقّق من الرمز ولا يتذكّر
    /// أي خطوة زمنية قُبلت، فيمكن إعادة استخدام رمز معترَض داخل نافذة الـ30 ثانية.
    /// </summary>
    public static class TotpService
    {
        private const int StepSeconds = 30;
        private const int Digits = 6;

        /// <summary>يعيد خطوة الزمن المطابقة للرمز (الحالية أو السابقة كما في Identity) أو null.</summary>
        public static long? FindMatchingStep(string? base32Key, string? code)
        {
            if (string.IsNullOrWhiteSpace(base32Key) || string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            var key = DecodeBase32(base32Key.Replace(" ", string.Empty).ToUpperInvariant());
            if (key.Length == 0)
            {
                return null;
            }

            var currentStep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / StepSeconds;
            foreach (var step in new[] { currentStep, currentStep - 1 })
            {
                if (string.Equals(Compute(key, step), code, StringComparison.Ordinal))
                {
                    return step;
                }
            }

            return null;
        }

        private static string Compute(byte[] key, long step)
        {
            var counter = new byte[8];
            for (var i = 7; i >= 0; i--)
            {
                counter[i] = (byte)(step & 0xFF);
                step >>= 8;
            }

            using var hmac = new HMACSHA1(key);
            var hash = hmac.ComputeHash(counter);
            var offset = hash[^1] & 0x0F;
            var binary = ((hash[offset] & 0x7F) << 24)
                         | ((hash[offset + 1] & 0xFF) << 16)
                         | ((hash[offset + 2] & 0xFF) << 8)
                         | (hash[offset + 3] & 0xFF);
            var otp = binary % 1000000;
            return otp.ToString(new string('0', Digits));
        }

        private static byte[] DecodeBase32(string input)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            var bits = 0;
            var value = 0;
            var output = new List<byte>(input.Length * 5 / 8);
            foreach (var c in input)
            {
                var index = alphabet.IndexOf(c);
                if (index < 0)
                {
                    continue;
                }

                value = (value << 5) | index;
                bits += 5;
                if (bits >= 8)
                {
                    output.Add((byte)((value >> (bits - 8)) & 0xFF));
                    bits -= 8;
                }
            }

            return output.ToArray();
        }
    }
}
