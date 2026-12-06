#nullable disable

using liaqatiV10.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    // يُفتح من رابط البريد بلا تسجيل دخول، فلا بد من AllowAnonymous مع تفعيل الدخول العام
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly SecurityAuditService _audit;

        public ResetPasswordModel(UserManager<User> userManager, SecurityAuditService audit)
        {
            _userManager = userManager;
            _audit = audit;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            public string Email { get; set; }

            [Required(ErrorMessage = "كلمة المرور مطلوبة")]
            [StringLength(100, MinimumLength = 10, ErrorMessage = "كلمة المرور يجب ألا تقل عن 10 أحرف")]
            [DataType(DataType.Password)]
            [Display(Name = "كلمة المرور الجديدة")]
            public string Password { get; set; }

            [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
            [DataType(DataType.Password)]
            [Display(Name = "تأكيد كلمة المرور")]
            [Compare("Password", ErrorMessage = "كلمتا المرور غير متطابقتين")]
            public string ConfirmPassword { get; set; }

            [Required]
            public string Code { get; set; }
        }

        public IActionResult OnGet(string code = null, string email = null)
        {
            // رابط ناقص أو تالف → نرشد المستخدم لطلب رابط جديد بدل صفحة 400
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(email))
            {
                return RedirectToPage("./ForgotPassword");
            }

            string decodedCode;
            try
            {
                decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return RedirectToPage("./ForgotPassword");
            }

            Input = new InputModel
            {
                Email = email,
                Code = decodedCode
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                _audit.Write("PasswordReset", "Success", userId: await _userManager.GetUserIdAsync(user), email: user.Email);
                return RedirectToPage("./ResetPasswordConfirmation");
            }

            _audit.Write("PasswordReset", "Fail", userId: user.Id,
                details: string.Join(",", result.Errors.Select(e => e.Code)));
            foreach (var message in result.Errors.Select(IdentityErrorTranslator.Translate).Distinct())
            {
                ModelState.AddModelError(string.Empty, message);
            }

            return Page();
        }
    }
}
