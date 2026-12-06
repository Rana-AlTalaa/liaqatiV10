#nullable disable

using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    [Authorize]
    public class ConfirmEmailChangeModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public ConfirmEmailChangeModel(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public string StatusMessage { get; set; }

        public bool Succeeded { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string email, string code)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code))
            {
                StatusMessage = "رابط التأكيد غير مكتمل. افتح صفحة البريد الإلكتروني واطلب رابطاً جديداً.";
                return Page();
            }

            // لا نسمح بتأكيد تغيير بريد حساب آخر: يجب أن يكون المستخدم الحالي هو صاحب الرابط
            var currentUserId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(currentUserId) || !string.Equals(currentUserId, userId, StringComparison.Ordinal))
            {
                StatusMessage = "رابط التأكيد غير صالح.";
                return Page();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                StatusMessage = "رابط التأكيد غير صالح.";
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

            var result = await _userManager.ChangeEmailAsync(user, email, code);
            if (!result.Succeeded)
            {
                StatusMessage = "تعذّر تغيير البريد الإلكتروني، قد يكون الرابط منتهي الصلاحية. اطلب رابطاً جديداً.";
                foreach (var error in result.Errors)
                {
                    if (error.Code == "DuplicateEmail")
                    {
                        StatusMessage = "هذا البريد مستخدم في حساب آخر.";
                    }
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            // تغيير البريد يُغيّر اسم المستخدم أيضاً لأنه مطابق للبريد في هذا المشروع
            var userNameResult = await _userManager.SetUserNameAsync(user, email);
            if (!userNameResult.Succeeded)
            {
                Succeeded = true;
                StatusMessage = $"تم تحديث بريدك الإلكتروني إلى {email}، لكن تعذّر تحديث اسم الدخول. تواصل مع الدعم.";
                return Page();
            }

            await _signInManager.RefreshSignInAsync(user);

            Succeeded = true;
            StatusMessage = $"تم تحديث بريدك الإلكتروني إلى {email}.";
            return Page();
        }
    }
}
