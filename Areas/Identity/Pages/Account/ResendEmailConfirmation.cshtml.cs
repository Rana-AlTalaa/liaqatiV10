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
    public class ResendEmailConfirmationModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly MyEmailService _emailSender;

        public ResendEmailConfirmationModel(UserManager<User> userManager, MyEmailService emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            [Display(Name = "البريد الإلكتروني")]
            public string Email { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);

            // رسالة موحّدة سواء وُجد المستخدم أم لا (منع حصر الحسابات)
            StatusMessage = "إن كان البريد مسجّلاً وغير مؤكد فستصلك رسالة التأكيد خلال دقائق.";

            if (user == null || await _userManager.IsEmailConfirmedAsync(user))
            {
                return Page();
            }

            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page("/Account/ConfirmEmail", pageHandler: null,
                values: new { area = "Identity", userId, code }, protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(Input.Email, "تأكيد بريدك الإلكتروني — لياقتي",
                EmailContent.Build("تأكيد البريد الإلكتروني",
                    "اضغط على الزر أدناه لتأكيد بريدك الإلكتروني وتفعيل حسابك في لياقتي.",
                    "تأكيد البريد الإلكتروني", callbackUrl!));

            return Page();
        }
    }
}
