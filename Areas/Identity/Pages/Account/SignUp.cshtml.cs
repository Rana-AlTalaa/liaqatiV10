using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Text.Encodings.Web;

namespace liaqatiV10.Pages.Accounts
{
    [AllowAnonymous]
    // 6 محاولات تسجيل في كل 5 دقائق لكل IP — يحدّ من إنشاء الحسابات الآلي
    [EnableRateLimiting("auth-sensitive")]
    public class SignUpModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<SignUpModel> _logger;
        private readonly MyEmailService _emailSender;

        public SignUpModel(SignInManager<User> signInManager, ILogger<SignUpModel> logger,
            UserManager<User> userManager, MyEmailService appEmailService)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userManager = userManager;
            _emailSender = appEmailService;
        }

        public class SignUpInputModel
        {
            [Required(ErrorMessage = "الاسم الأول مطلوب")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "الاسم الأول يجب أن يكون بين حرفين و50 حرفاً")]
            [Display(Name = "الاسم الأول")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "اسم العائلة مطلوب")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "اسم العائلة يجب أن يكون بين حرفين و50 حرفاً")]
            [Display(Name = "اسم العائلة")]
            public string LastName { get; set; }

            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            [Display(Name = "البريد الإلكتروني")]
            public string Email { get; set; }

            [Required(ErrorMessage = "رقم الهاتف مطلوب")]
            [Display(Name = "رقم الهاتف")]
            [RegularExpression(@"^\d{10}$", ErrorMessage = "أدخل رقم هاتف صحيح مكوّن من 10 أرقام")]
            public string PhoneNumber { get; set; }

            [Required(ErrorMessage = "كلمة المرور مطلوبة")]
            [StringLength(100, MinimumLength = 10, ErrorMessage = "كلمة المرور يجب ألا تقل عن 10 أحرف")]
            [Display(Name = "كلمة المرور")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
            [Display(Name = "تأكيد كلمة المرور")]
            [Compare(nameof(Password), ErrorMessage = "لا يوجد تطابق مع كلمة المرور التي قمت بإدخالها")]
            [DataType(DataType.Password)]
            public string ConfirmPassword { get; set; }
        }

        [BindProperty]
        public SignUpInputModel InputModel { get; set; }

        public string? ReturnUrl { get; set; }

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("/Home/Index", new { area = "" });
            }
            ReturnUrl = returnUrl;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (DisposableEmailDomains.IsDisposable(InputModel.Email))
            {
                ModelState.AddModelError("InputModel.Email", "لا نقبل التسجيل ببريد مؤقت. استخدم بريداً تدوم ملكيته.");
                return Page();
            }

            // إن كان البريد مسجّلاً فلا نكشف ذلك: نُبلّغ صاحب البريد فقط، ونعرض نفس صفحة التحقق
            var existingUser = await _userManager.FindByEmailAsync(InputModel.Email);
            if (existingUser != null)
            {
                await NotifyExistingAccountAsync(existingUser);
                return RedirectToPage("RegisterConfirmation", new { email = InputModel.Email, returnUrl });
            }

            var newUser = new User
            {
                Fname = InputModel.FirstName,
                Lname = InputModel.LastName,
                UserName = InputModel.Email,
                Email = InputModel.Email,
                PhoneNumber = InputModel.PhoneNumber,
                Active = true
            };

            var result = await _userManager.CreateAsync(newUser, InputModel.Password);
            if (!result.Succeeded)
            {
                // Distinct: Identity يُرجع أحياناً أكثر من خطأ بنفس المعنى (DuplicateUserName + DuplicateEmail)
                foreach (var message in result.Errors.Select(IdentityErrorTranslator.Translate).Distinct())
                {
                    ModelState.AddModelError(string.Empty, message);
                }
                return Page();
            }

            _logger.LogInformation("User created a new account.");

            // ملاحظة أمان: لا تُمنح صلاحية "خبير" عند التسجيل إلا بعد موافقة إدارية
            await _userManager.AddClaimAsync(newUser, new Claim("UserType", "Client"));

            var userId = await _userManager.GetUserIdAsync(newUser);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page("/Account/ConfirmEmail", pageHandler: null,
                values: new { area = "Identity", userId, code, returnUrl }, protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(InputModel.Email, "تأكيد حسابك في لياقتي",
                EmailContent.Build("أهلاً بك في لياقتي", "اضغط على الزر أدناه لتأكيد بريدك الإلكتروني وبدء استخدام حسابك.",
                    "تأكيد البريد الإلكتروني", callbackUrl!));

            if (_userManager.Options.SignIn.RequireConfirmedAccount)
            {
                return RedirectToPage("RegisterConfirmation", new { email = InputModel.Email, returnUrl });
            }

            await _signInManager.SignInAsync(newUser, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        /// <summary>
        /// تنبيه لصاحب البريد عند محاولة التسجيل به مرة أخرى، بدل عرض «البريد مسجّل بالفعل»
        /// الذي يكشف وجود الحسابات. الحالتان (حساب جديد/مسجّل) تنتهيان لنفس صفحة التحقق.
        /// </summary>
        private async Task NotifyExistingAccountAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return;
            }

            var loginUrl = Url.Page("/Account/Login", pageHandler: null,
                values: new { area = "Identity" }, protocol: Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email, "محاولة إنشاء حساب ببريدك — لياقتي",
                EmailContent.Build("بريدك مسجّل لدينا بالفعل",
                    "وصلنا طلب لإنشاء حساب جديد بهذا البريد. إن كنت أنت، سجّل الدخول أو استخدم «نسيت كلمة المرور». وإن لم تكن أنت، تجاهل هذه الرسالة.",
                    "تسجيل الدخول", loginUrl!));
        }
    }
}
