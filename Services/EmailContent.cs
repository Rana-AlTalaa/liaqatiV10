using System.Text.Encodings.Web;

namespace liaqatiV10.Services
{
    /// <summary>
    /// قالب HTML موحّد لرسائل قسم الحسابات (تأكيد البريد، استعادة كلمة المرور…)
    /// بألوان الهوية البصرية: #8E3AB8 للأزرار و#7E2FA5 للنصوص.
    /// </summary>
    public static class EmailContent
    {
        public static string Build(string title, string message, string buttonText, string url, string? footerNote = null)
        {
            var safeUrl = HtmlEncoder.Default.Encode(url);
            var safeTitle = HtmlEncoder.Default.Encode(title);
            var safeMessage = HtmlEncoder.Default.Encode(message);
            var safeButton = HtmlEncoder.Default.Encode(buttonText);
            var note = string.IsNullOrWhiteSpace(footerNote)
                ? "إن لم تكن أنت من طلب هذه الرسالة فتجاهلها، ولن يحدث أي تغيير على حسابك."
                : HtmlEncoder.Default.Encode(footerNote);

            return $@"<!DOCTYPE html>
<html lang=""ar"" dir=""rtl"">
<head><meta charset=""utf-8"" /><meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" /></head>
<body style=""margin:0;padding:24px 12px;background-color:#F2EEFB;font-family:'Tajawal',Tahoma,Arial,sans-serif;direction:rtl;"">
  <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" border=""0"" width=""100%"" style=""max-width:520px;margin:0 auto;background-color:#ffffff;border-radius:12px;border:1px solid #E5E7EB;"">
    <tr>
      <td style=""padding:26px 24px 10px;text-align:center;"">
        <div style=""font-size:20px;font-weight:800;color:#632189;letter-spacing:.3px;"">لياقتي</div>
      </td>
    </tr>
    <tr>
      <td style=""padding:6px 24px 0;text-align:center;"">
        <h1 style=""margin:0 0 10px;font-size:20px;line-height:1.5;color:#111827;"">{safeTitle}</h1>
        <p style=""margin:0 0 22px;font-size:15px;line-height:1.8;color:#374151;"">{safeMessage}</p>
      </td>
    </tr>
    <tr>
      <td style=""padding:0 24px 24px;text-align:center;"">
        <a href=""{safeUrl}"" style=""display:inline-block;padding:13px 30px;background-color:#8E3AB8;color:#ffffff;font-size:15px;font-weight:700;text-decoration:none;border-radius:999px;"">{safeButton}</a>
      </td>
    </tr>
    <tr>
      <td style=""padding:16px 24px 22px;border-top:1px solid #E5E7EB;text-align:center;"">
        <p style=""margin:0 0 8px;font-size:12px;line-height:1.8;color:#6B7280;"">{note}</p>
        <p style=""margin:0;font-size:12px;color:#9CA3AF;"">© {DateTime.Now.Year} لياقتي — جميع الحقوق محفوظة</p>
      </td>
    </tr>
  </table>
</body>
</html>";
        }
    }
}
