#nullable disable

using liaqatiV10.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginWith2faModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<LoginWith2faModel> _logger;
        private readonly SecurityAuditService _audit;
        private readonly IMemoryCache _cache;

        public LoginWith2faModel(SignInManager<User> signInManager, ILogger<LoginWith2faModel> logger,
            SecurityAuditService audit, IMemoryCache cache)
        {
            _signInManager = signInManager;
            _logger = logger;
            _audit = audit;
            _cache = cache;
        }

        private static string ReplayKey(string userId) => $"totp-replay:{userId}";

        [BindProperty]
        public InputModel Input { get; set; }

        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "رمز التحقق مطلوب")]
            [StringLength(20, MinimumLength = 6, ErrorMessage = "أدخل رمز التحقق أو رمز الاسترداد")]
            [DataType(DataType.Text)]
            [Display(Name = "رمز التحقق أو رمز الاسترداد")]
            public string TwoFactorCode { get; set; }

            [Display(Name = "تذكر هذا الجهاز")]
            public bool RememberMachine { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(bool rememberMe, string returnUrl = null)
        {
            // يحمي الصفحة: لا تُعرض إلا بعد كلمة مرور صحيحة (كوكي المرحلة الأولى)
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return RedirectToPage("./Login");
            }

            ReturnUrl = returnUrl;
            RememberMe = rememberMe;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(bool rememberMe, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ReturnUrl = returnUrl;
                RememberMe = rememberMe;
                return Page();
            }

            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null)
            {
                return RedirectToPage("./Login");
            }

            var code = Input.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);
            var userManager = _signInManager.UserManager;

            // رمز TOTP صالح 30 ثانية ويقبل Identity الخطوة الحالية والسابقة، فبدون هذا الفحص
            // يمكن إعادة استخدام رمز اعترضه المهاجم داخل نفس النافذة (replay).
            var authenticatorKey = await userManager.GetAuthenticatorKeyAsync(user);
            var matchedStep = TotpService.FindMatchingStep(authenticatorKey, code);
            if (matchedStep.HasValue
                && _cache.TryGetValue<long>(ReplayKey(user.Id), out var lastUsedStep)
                && lastUsedStep >= matchedStep.Value)
            {
                _audit.Write("Login2fa", "Fail", userId: user.Id, details: "code-replay");
                ModelState.AddModelError(string.Empty, "استُخدم هذا الرمز مسبقاً. انتظر ظهور الرمز التالي في تطبيق المصادقة ثم أدخله.");
                ReturnUrl = returnUrl;
                RememberMe = rememberMe;
                return Page();
            }

            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(code, rememberMe, Input.RememberMachine);

            if (result.Succeeded)
            {
                if (matchedStep.HasValue)
                {
                    _cache.Set(ReplayKey(user.Id), matchedStep.Value, TimeSpan.FromMinutes(5));
                }

                await userManager.ResetAccessFailedCountAsync(user);
                _audit.Write("Login2fa", "Success", userId: await _signInManager.UserManager.GetUserIdAsync(user));
                _logger.LogInformation("نجح دخول مستخدم بالتحقق بخطوتين.");
                return LocalRedirect(SafeReturnUrl(returnUrl));
            }

            if (result.IsLockedOut)
            {
                _audit.Write("Login2fa", "Locked", userId: user.Id, details: "locked-out");
                _logger.LogWarning("حساب مقفل بعد محاولات تحقق فاشلة.");
                return RedirectToPage("./Lockout");
            }

            // قد يكون المُدخل رمز استرداد بدل رمز التطبيق
            var recoveryResult = await _signInManager.TwoFactorRecoveryCodeSignInAsync(code);
            if (recoveryResult.Succeeded)
            {
                await userManager.ResetAccessFailedCountAsync(user);
                _audit.Write("Login2fa", "Success", userId: await _signInManager.UserManager.GetUserIdAsync(user), details: "recovery-code");
                _logger.LogInformation("نجح دخول مستخدم برمز استرداد.");
                return LocalRedirect(SafeReturnUrl(returnUrl));
            }

            if (recoveryResult.IsLockedOut)
            {
                _audit.Write("Login2fa", "Locked", userId: user.Id, details: "locked-out");
                return RedirectToPage("./Lockout");
            }

            // رمز خاطئ: يُحتسب في عدّاد القفل حتى لا يكون رمز من 6 أرقام قابلاً للتخمين بلا حد
            var failedAttempt = await userManager.AccessFailedAsync(user);
            if (failedAttempt.Succeeded && await userManager.IsLockedOutAsync(user))
            {
                _audit.Write("Login2fa", "Locked", userId: user.Id, details: "too-many-attempts");
                return RedirectToPage("./Lockout");
            }

            _audit.Write("Login2fa", "Fail", userId: user.Id, details: "invalid-code");
            ModelState.AddModelError(string.Empty, "الرمز غير صحيح أو انتهت صلاحيته، حاول مرة أخرى.");
            ReturnUrl = returnUrl;
            RememberMe = rememberMe;
            return Page();
        }

        /// <summary>يعيد مساراً محلياً آمناً فقط، وإلا الصفحة الرئيسية (منع Open Redirect).</summary>
        private string SafeReturnUrl(string returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return returnUrl;
            }
            return Url.Content("~/");
        }
    }
}
