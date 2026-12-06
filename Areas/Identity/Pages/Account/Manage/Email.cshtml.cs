#nullable disable

using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using liaqatiV10.Services;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    public class EmailModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly MyEmailService _emailSender;

        public EmailModel(UserManager<User> userManager, MyEmailService emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public string Email { get; set; }

        public bool IsEmailConfirmed { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "البريد الإلكتروني الجديد مطلوب")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            [Display(Name = "البريد الإلكتروني الجديد")]
            public string NewEmail { get; set; }

            // تأكيد الهوية بكلمة المرور قبل طلب تغيير البريد
            [DataType(DataType.Password)]
            [Display(Name = "كلمة المرور الحالية")]
            public string CurrentPassword { get; set; }
        }

        private async Task LoadAsync(User user)
        {
            var email = await _userManager.GetEmailAsync(user);
            Email = email;
            Input = new InputModel { NewEmail = email };
            IsEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            await LoadAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostChangeEmailAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync(user);
                return Page();
            }

            var email = await _userManager.GetEmailAsync(user);
            var newEmail = Input.NewEmail.Trim();

            if (string.Equals(newEmail, email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["StatusMessage"] = "البريد الجديد مطابق لبريدك الحالي.";
                return RedirectToPage();
            }

            // التحقق من عدم ارتباط البريد الجديد بحساب آخر قبل إرسال رابط التأكيد
            var existingOwner = await _userManager.FindByEmailAsync(newEmail);
            if (existingOwner != null && !string.Equals(existingOwner.Id, user.Id, StringComparison.Ordinal))
            {
                ModelState.AddModelError("Input.NewEmail", "هذا البريد مستخدم في حساب آخر.");
                await LoadAsync(user);
                Input.NewEmail = newEmail;
                return Page();
            }

            // جلسة مسروقة لا تكفي لتثبيت بريد المهاجم: يجب تأكيد كلمة المرور الحالية
            if (await _userManager.HasPasswordAsync(user))
            {
                if (string.IsNullOrWhiteSpace(Input.CurrentPassword))
                {
                    ModelState.AddModelError("Input.CurrentPassword", "أدخل كلمة المرور الحالية لتأكيد تغيير البريد.");
                    await LoadAsync(user);
                    Input.NewEmail = newEmail;
                    return Page();
                }

                if (!await _userManager.CheckPasswordAsync(user, Input.CurrentPassword))
                {
                    ModelState.AddModelError("Input.CurrentPassword", "كلمة المرور الحالية غير صحيحة.");
                    await LoadAsync(user);
                    Input.NewEmail = newEmail;
                    return Page();
                }
            }

            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page("/Account/Manage/ConfirmEmailChange", pageHandler: null,
                values: new { area = "Identity", userId, email = newEmail, code }, protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(newEmail, "تأكيد تغيير البريد الإلكتروني — لياقتي",
                EmailContent.Build("تأكيد البريد الجديد",
                    "وصلنا طلب لتغيير بريد حسابك في لياقتي. اضغط على الزر أدناه لتأكيد البريد الجديد.",
                    "تأكيد البريد الجديد", callbackUrl!));

            TempData["StatusMessage"] = "أرسلنا رابط التأكيد إلى بريدك الجديد، افتحه لإتمام التغيير.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSendVerificationEmailAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var userId = await _userManager.GetUserIdAsync(user);
            var email = await _userManager.GetEmailAsync(user);
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["StatusMessage"] = "خطأ: لا يوجد بريد إلكتروني مرتبط بهذا الحساب.";
                return RedirectToPage();
            }
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page("/Account/ConfirmEmail", pageHandler: null,
                values: new { area = "Identity", userId, code }, protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(email!, "تأكيد بريدك الإلكتروني — لياقتي",
                EmailContent.Build("تأكيد البريد الإلكتروني",
                    "اضغط على الزر أدناه لتأكيد بريدك الإلكتروني وتفعيل حسابك في لياقتي.",
                    "تأكيد البريد الإلكتروني", callbackUrl!));

            TempData["StatusMessage"] = "أرسلنا رابط التأكيد، راجع بريدك الإلكتروني.";
            return RedirectToPage();
        }
    }
}
