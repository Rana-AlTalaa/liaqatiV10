using liaqatiV10.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace liaqatiV10.Pages.Accounts
{
    [AllowAnonymous]
    // 20 طلباً في الدقيقة لكل IP — يحدّ من تخمين كلمات المرور
    [EnableRateLimiting("auth-login")]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly UserManager<User> _userManager;
        private readonly SecurityAuditService _audit;

        public LoginModel(SignInManager<User> signInManager, ILogger<LoginModel> logger, UserManager<User> userManager,
            SecurityAuditService audit)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userManager = userManager;
            _audit = audit;
        }

        public class LogInputModel
        {
            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [Display(Name = "البريد الإلكتروني")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            public string Email { get; set; }

            [Required(ErrorMessage = "كلمة المرور مطلوبة")]
            [Display(Name = "كلمة المرور")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "تذكرني")]
            public bool RememberMe { get; set; }
        }

        [BindProperty]
        public LogInputModel Input { get; set; }

        // retUrl: اسم المعامل المستخدم داخل المشروع — ReturnUrl: الاسم الذي يضيفه نظام المصادقة تلقائياً
        [BindProperty(SupportsGet = true)]
        public string? retUrl { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public IActionResult OnGet()
        {
            // مستخدم مسجّل يفتح صفحة الدخول → نعيده للرئيسية بدل نموذج فارغ
            if (User.Identity?.IsAuthenticated == true)
            {
                return LocalRedirect(SafeReturnUrl());
            }
            return Page();
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            _audit.Write("Logout", "Success", userId: _userManager.GetUserId(User));
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToPage("/Home/Index", new { area = "" });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var target = SafeReturnUrl();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // رسالة واحدة موحّدة حتى لا نكشف أي البريد مسجّل
                _audit.Write("Login", "Fail", email: Input.Email, details: "unknown-account");
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return Page();
            }

            // منع تسجيل الدخول للحسابات المعطّلة إدارياً (isdisabled أو Disabled)
            var userClaims = await _userManager.GetClaimsAsync(user);
            if (userClaims.Any(c => (c.Type == "isdisabled" || c.Type == Database.Disabled) && c.Value == "true"))
            {
                _audit.Write("Login", "Fail", userId: user.Id, email: user.Email, details: "disabled-account");
                ModelState.AddModelError(string.Empty, "هذا الحساب معطّل حالياً، تواصل مع الدعم الفني.");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!, Input.Password, Input.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                _audit.Write("Login", "Success", userId: await _userManager.GetUserIdAsync(user), email: user.Email);
                _logger.LogInformation("User {Email} logged in.", Input.Email);
                return LocalRedirect(target);
            }

            // الحساب مفعّل عليه التحقق بخطوتين → ننتقل لإدخال الرمز (كوكي المرحلة الأولى وضعها SignInManager)
            if (result.RequiresTwoFactor)
            {
                return RedirectToPage("./LoginWith2fa", new { rememberMe = Input.RememberMe, returnUrl = target });
            }

            if (result.IsLockedOut)
            {
                _audit.Write("Login", "Locked", userId: user.Id, email: user.Email, details: "locked-out");
                _logger.LogWarning("User {Email} is locked out.", Input.Email);
                return RedirectToPage("./Lockout");
            }

            if (result.IsNotAllowed)
            {
                _audit.Write("Login", "Fail", userId: user.Id, email: user.Email, details: "email-not-confirmed");
                ModelState.AddModelError(string.Empty, "يجب تأكيد بريدك الإلكتروني قبل تسجيل الدخول.");
                return Page();
            }

            _audit.Write("Login", "Fail", userId: user.Id, email: user.Email, details: "invalid-password");
            ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
            return Page();
        }

        /// <summary>يعيد مساراً محلياً آمناً فقط، وإلا الصفحة الرئيسية (منع Open Redirect).</summary>
        private string SafeReturnUrl()
        {
            var candidate = ReturnUrl ?? retUrl;
            if (!string.IsNullOrWhiteSpace(candidate) && Url.IsLocalUrl(candidate))
            {
                return candidate;
            }
            return Url.Content("~/");
        }
    }
}
