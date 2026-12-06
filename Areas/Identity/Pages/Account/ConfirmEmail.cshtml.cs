#nullable disable

using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<User> _userManager;

        public ConfirmEmailModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public bool Succeeded { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(code))
            {
                StatusMessage = "رابط التأكيد غير مكتمل، اطلب رابطاً جديداً.";
                return Page();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                // لا نكشف وجود/عدم وجود المستخدم
                StatusMessage = "رابط التأكيد غير صالح.";
                return Page();
            }

            if (await _userManager.IsEmailConfirmedAsync(user))
            {
                Succeeded = true;
                StatusMessage = "بريدك الإلكتروني مؤكد بالفعل، يمكنك تسجيل الدخول.";
                return Page();
            }

            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                StatusMessage = "رابط التأكيد غير صالح.";
                return Page();
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);
            Succeeded = result.Succeeded;
            StatusMessage = result.Succeeded
                ? "شكراً لك، تم تأكيد بريدك الإلكتروني بنجاح."
                : "حدث خطأ أثناء تأكيد بريدك الإلكتروني، اطلب رابطاً جديداً.";
            return Page();
        }
    }
}
