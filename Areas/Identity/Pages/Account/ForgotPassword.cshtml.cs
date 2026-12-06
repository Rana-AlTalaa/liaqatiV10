#nullable disable

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    // 6 طلبات في كل 5 دقائق لكل IP — يمنع إغراق البريد
    [EnableRateLimiting("auth-sensitive")]
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly MyEmailService _emailSender;

        public ForgotPasswordModel(UserManager<User> userManager, MyEmailService emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            [Display(Name = "البريد الإلكتروني")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);

            // لا نكشف وجود الحساب: نفس النتيجة سواء وُجد المستخدم أم لا
            if (user == null)
            {
                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page("/Account/ResetPassword", pageHandler: null,
                values: new { area = "Identity", code, Email = user.Email }, protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(Input.Email, "استعادة كلمة المرور — لياقتي",
                EmailContent.Build("استعادة كلمة المرور",
                    "وصلنا طلب لإعادة تعيين كلمة المرور لحسابك. اضغط على الزر أدناه لتعيين كلمة مرور جديدة.",
                    "تعيين كلمة مرور جديدة", callbackUrl!));

            return RedirectToPage("./ForgotPasswordConfirmation");
        }
    }
}
