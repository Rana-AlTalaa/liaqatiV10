#nullable disable

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    public class PersonalDataModel : PageModel
    {
        private readonly UserManager<User> _userManager;

        public PersonalDataModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public string Email { get; set; }

        public string FullName { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public int LinkedLogins { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            Email = user.Email;
            FullName = $"{user.Fname} {user.Lname}".Trim();
            TwoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
            LinkedLogins = (await _userManager.GetLoginsAsync(user)).Count;

            return Page();
        }

        public async Task<IActionResult> OnPostDownloadAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var claims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var logins = await _userManager.GetLoginsAsync(user);

            var data = new Dictionary<string, object>
            {
                ["معرّف الحساب"] = user.Id,
                ["البريد الإلكتروني"] = user.Email,
                ["البريد مؤكد"] = user.EmailConfirmed,
                ["الاسم الأول"] = user.Fname,
                ["اسم العائلة"] = user.Lname,
                ["رقم الهاتف"] = user.PhoneNumber,
                ["تاريخ الميلاد"] = user.DateOfBirth?.ToString("yyyy-MM-dd"),
                ["الطول (سم)"] = user.Height,
                ["الوزن (كغم)"] = user.Wieght,
                ["العنوان"] = user.Address,
                ["الجنس"] = user.Gender == Gender.Male ? "ذكر" : "أنثى",
                ["الصورة الشخصية"] = user.Photo,
                ["التحقق بخطوتين مفعّل"] = user.TwoFactorEnabled,
                ["حسابات خارجية مرتبطة"] = logins.Select(l => l.LoginProvider).ToList(),
                ["الأدوار"] = roles,
                ["المطالبات"] = claims.Select(c => new { النوع = c.Type, القيمة = c.Value }).ToList(),
                ["تاريخ التصدير"] = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'")
            };

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            // بيانات شخصية: لا تُخزَّن في ذاكرة وسيطة أو كاش المتصفح
            Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            Response.Headers.Pragma = "no-cache";

            return File(
                Encoding.UTF8.GetBytes(json),
                "application/json; charset=utf-8",
                "liaqati-my-data.json");
        }
    }
}
