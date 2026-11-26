using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Text.Encodings.Web;

namespace liaqatiV10.Pages.Accounts
{
    [AllowAnonymous]
    public class SignUpModel : PageModel
    {

        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<SignUpModel> _logger;
        private readonly MyEmailService _emailSender;


        public SignUpModel(SignInManager<User> signInManager, ILogger<SignUpModel> logger, UserManager<User> userManager, MyEmailService appEmailService, RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userManager = userManager;
            _emailSender = appEmailService;
            _roleManager = roleManager;
        }
        public class SignUpInputModel
        {
            [Required(ErrorMessage = "الاسم الأول مطلوب")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "الاسم الأول يجب أن يكون بين حرفين و50 حرفاً")]
            [Display(Name = "الإسم الأول")]
            public string FirstName { get; set; }
            [Required(ErrorMessage = "اسم العائلة مطلوب")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "اسم العائلة يجب أن يكون بين حرفين و50 حرفاً")]
            [Display(Name = "الإسم الثاني")]
            public string LastName { get; set; }
            [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
            [EmailAddress(ErrorMessage = "أدخل بريداً إلكترونياً صحيحاً")]
            [Display(Name = "بريدك الإلكتروني")]
            public string Email { get; set; }
            [Required(ErrorMessage = "رقم الهاتف مطلوب")]
            [Display(Name = "هاتفك")]
            [RegularExpression(@"^\d{10}$", ErrorMessage = "أدخل رقم هاتف صحيح مكوّن من 10 أرقام")]
            public string PhoneNumber { get; set; }
            [Required(ErrorMessage = "كلمة المرور مطلوبة")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "كلمة المرور يجب ألا تقل عن 6 أحرف")]
            [Display(Name = "كلمة المرور")]
            [DataType(DataType.Password)]
            public string Password { get; set; }
            [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
            [Display(Name = "تأكيد كلمة المرور")]
            [Compare(nameof(Password), ErrorMessage = "لا يوجد تطابق مع كلمة المرور التي قمت بإدخالها")]
            [DataType(DataType.Password)]
            public string ConfirmPassword { get; set; }
        }

        // ترجمة أخطاء Identity الشائعة إلى رسائل عربية مفهومة تُعرض في أعلى الصفحة
        private static string TranslateIdentityError(IdentityError error) => error.Code switch
        {
            "DuplicateUserName" or "DuplicateEmail" => "هذا البريد الإلكتروني مسجّل بالفعل، جرّب تسجيل الدخول أو استخدم بريداً آخر.",
            "PasswordTooShort" => "كلمة المرور قصيرة جداً، يجب أن تكون 6 أحرف على الأقل.",
            "InvalidEmail" => "البريد الإلكتروني غير صالح.",
            "InvalidUserName" => "اسم المستخدم غير صالح.",
            _ => error.Description
        };

        [BindProperty]
        public SignUpInputModel InputModel { get; set; }
        public string ReturnUrl { get; set; }
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        }
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                //if (!InputModel.IAgree)
                //{
                //    ModelState.AddModelError(string.Empty, "You must agree on the webiste rules and terms.");
                //    return Page();
                //}

                User n_user = new() { Fname = InputModel.FirstName, Lname = InputModel.LastName, UserName = InputModel.Email, Email = InputModel.Email, PhoneNumber = InputModel.PhoneNumber };

                var result = await _userManager.CreateAsync(n_user, InputModel.Password);
                if (result.Succeeded)
                {


                    _logger.LogInformation("User created a new account");

                    // ملاحظة أمان: لا تُمنح صلاحية "خبير" عند التسجيل إلا بعد موافقة إدارية
                    await _userManager.AddClaimAsync(n_user, new Claim("UserType", "Client"));
                    var userId = await _userManager.GetUserIdAsync(user: n_user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(n_user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page("/Account/ConfirmEmail",
                        pageHandler: null, values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl }, protocol: Request.Scheme);

                    await _emailSender.SendEmailAsync(InputModel.Email, "Confirm your email",
                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = InputModel.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(n_user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                // Distinct: Identity يُرجع أحياناً أكثر من خطأ بنفس المعنى (DuplicateUserName + DuplicateEmail)
                foreach (var message in result.Errors.Select(TranslateIdentityError).Distinct())
                {
                    ModelState.AddModelError(string.Empty, message);
                }


                return Page();



            }

            // عرض رسائل التحقق وإبقاء مدخلات المستخدم عند فشل التحقق
            return Page();

        }
    }
}
