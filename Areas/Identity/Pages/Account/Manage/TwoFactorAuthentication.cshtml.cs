#nullable disable

using System.Globalization;
using System.Text.Encodings.Web;
using liaqatiV10.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    public class TwoFactorAuthenticationModel : PageModel
    {
        // نفس الصيغة القياسية التي تفهمها تطبيقات المصادقة
        private const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";

        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<TwoFactorAuthenticationModel> _logger;
        private readonly SecurityAuditService _audit;

        public TwoFactorAuthenticationModel(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            ILogger<TwoFactorAuthenticationModel> logger,
            SecurityAuditService audit)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _audit = audit;
        }

        public bool Is2faEnabled { get; set; }

        public int RecoveryCodesLeft { get; set; }

        public string SharedKey { get; set; }

        public string AuthenticatorUri { get; set; }

        public string[] RecoveryCodes { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "رمز التحقق مطلوب")]
            [StringLength(9, MinimumLength = 6, ErrorMessage = "أدخل الرمز المكوّن من 6 أرقام")]
            [DataType(DataType.Text)]
            [Display(Name = "رمز التحقق")]
            public string Code { get; set; }

            // كلمة المرور الحالية: مطلوبة فقط عند تعطيل التحقق بخطوتين أو إعادة تعيين مفتاحه
            [DataType(DataType.Password)]
            [Display(Name = "كلمة المرور الحالية")]
            public string Password { get; set; }
        }

        private async Task LoadAsync(User user)
        {
            Is2faEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
            RecoveryCodesLeft = await _userManager.CountRecoveryCodesAsync(user);

            // المفتاح يُنشأ مرة واحدة ويبقى نفسه حتى إعادة التعيين
            var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            if (string.IsNullOrEmpty(unformattedKey))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            SharedKey = FormatKey(unformattedKey);
            var email = await _userManager.GetEmailAsync(user);
            AuthenticatorUri = string.Format(
                CultureInfo.InvariantCulture,
                AuthenticatorUriFormat,
                UrlEncoder.Default.Encode("لياقتي"),
                UrlEncoder.Default.Encode(email ?? "user"),
                unformattedKey);
        }

        private static string FormatKey(string unformattedKey)
        {
            var result = new System.Text.StringBuilder();
            var currentPosition = 0;
            while (currentPosition + 4 < unformattedKey.Length)
            {
                result.Append(unformattedKey.AsSpan(currentPosition, 4)).Append(' ');
                currentPosition += 4;
            }
            if (currentPosition < unformattedKey.Length)
            {
                result.Append(unformattedKey.AsSpan(currentPosition));
            }
            return result.ToString().ToLowerInvariant();
        }

        /// <summary>
        /// تأكيد الهوية بكلمة المرور قبل العمليات التي تُضعف الحماية (تعطيل/إعادة تعيين 2FA).
        /// حسابات بلا كلمة مرور (دخول خارجي) تُقبل لأنها لا تُدخِل كلمة مرور.
        /// </summary>
        private async Task<bool> ConfirmPasswordAsync(User user)
        {
            if (!await _userManager.HasPasswordAsync(user))
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(Input.Password))
            {
                ModelState.AddModelError(string.Empty, "أدخل كلمة المرور الحالية لتأكيد العملية.");
                return false;
            }

            if (!await _userManager.CheckPasswordAsync(user, Input.Password))
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور الحالية غير صحيحة.");
                return false;
            }

            return true;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            await LoadAsync(user);

            // الرموز تُمرَّر عبر TempData بعد التفعيل فقط (حتى لا تُولَّد في كل زيارة)
            if (TempData["RecoveryCodes"] is string codes && !string.IsNullOrEmpty(codes))
            {
                RecoveryCodes = codes.Split('|', StringSplitOptions.RemoveEmptyEntries);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostEnableAuthenticatorAsync()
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

            // التطبيقات تعرض الرمز أحياناً مع مسافة أو شرطة
            var verificationCode = Input.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
            var isTokenValid = await _userManager.VerifyTwoFactorTokenAsync(
                user, _userManager.Options.Tokens.AuthenticatorTokenProvider, verificationCode);

            if (!isTokenValid)
            {
                ModelState.AddModelError("Input.Code", "رمز التحقق غير صحيح، تأكد من الوقت في هاتفك وحاول مرة أخرى.");
                await LoadAsync(user);
                return Page();
            }

            await _userManager.SetTwoFactorEnabledAsync(user, true);
            var userId = await _userManager.GetUserIdAsync(user);
            _audit.Write("TwoFactorEnabled", "Success", userId: userId, email: user.Email);
            _logger.LogInformation("المستخدم {UserId} فعّل التحقق بخطوتين.", userId);

            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            TempData["RecoveryCodes"] = string.Join('|', recoveryCodes ?? Array.Empty<string>());
            TempData["StatusMessage"] = "تم تفعيل التحقق بخطوتين. احفظ رموز الاسترداد في مكان آمن.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostGenerateRecoveryCodesAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (!await _userManager.GetTwoFactorEnabledAsync(user))
            {
                TempData["StatusMessage"] = "خطأ: فعّل التحقق بخطوتين أولاً لتوليد رموز استرداد.";
                return RedirectToPage();
            }

            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            _audit.Write("TwoFactorRecoveryCodes", "Success", userId: await _userManager.GetUserIdAsync(user));
            TempData["RecoveryCodes"] = string.Join('|', recoveryCodes ?? Array.Empty<string>());
            TempData["StatusMessage"] = "تم توليد رموز استرداد جديدة، والرموز القديمة لم تعد صالحة.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostResetAuthenticatorAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (!await ConfirmPasswordAsync(user))
            {
                await LoadAsync(user);
                return Page();
            }

            // إعادة التعيين توقف التحقق بخطوتين حتى يُسجَّل التطبيق من جديد
            await _userManager.SetTwoFactorEnabledAsync(user, false);
            await _userManager.ResetAuthenticatorKeyAsync(user);
            await _signInManager.RefreshSignInAsync(user);

            _audit.Write("TwoFactorReset", "Success", userId: await _userManager.GetUserIdAsync(user), email: user.Email);
            _logger.LogInformation("المستخدم {UserId} أعاد تعيين مفتاح تطبيق المصادقة.",
                await _userManager.GetUserIdAsync(user));
            TempData["StatusMessage"] = "تم إعادة تعيين مفتاح المصادقة. التحقق بخطوتين متوقف الآن حتى تسجّل التطبيق مجدداً.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDisable2faAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (!await ConfirmPasswordAsync(user))
            {
                await LoadAsync(user);
                return Page();
            }

            await _userManager.SetTwoFactorEnabledAsync(user, false);
            _audit.Write("TwoFactorDisabled", "Success", userId: await _userManager.GetUserIdAsync(user), email: user.Email);
            _logger.LogInformation("المستخدم {UserId} عطّل التحقق بخطوتين.",
                await _userManager.GetUserIdAsync(user));
            TempData["StatusMessage"] = "تم تعطيل التحقق بخطوتين.";

            return RedirectToPage();
        }
    }
}
