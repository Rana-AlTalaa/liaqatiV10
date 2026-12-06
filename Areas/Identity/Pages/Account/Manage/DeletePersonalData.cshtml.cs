#nullable disable

using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    public class DeletePersonalDataModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly LiaqatiDBContext _db;
        private readonly ILogger<DeletePersonalDataModel> _logger;

        public DeletePersonalDataModel(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            LiaqatiDBContext db,
            ILogger<DeletePersonalDataModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _db = db;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public bool RequirePassword { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "كلمة المرور مطلوبة لتأكيد الحذف")]
            [DataType(DataType.Password)]
            [Display(Name = "كلمة المرور الحالية")]
            public string Password { get; set; }

            [Range(typeof(bool), "true", "true", ErrorMessage = "يجب تأكيد رغبتك في حذف الحساب")]
            public bool Confirm { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            RequirePassword = await _userManager.HasPasswordAsync(user);
            if (!RequirePassword)
            {
                // حساب بلا كلمة مرور (تسجيل خارجي) لا يمكن تأكيد الحذف بكلمة مرور
                TempData["StatusMessage"] = "خطأ: لا يمكن حذف حساب بلا كلمة مرور من هذه الصفحة.";
                return RedirectToPage("./PersonalData");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            RequirePassword = await _userManager.HasPasswordAsync(user);
            if (!RequirePassword)
            {
                TempData["StatusMessage"] = "خطأ: لا يمكن حذف حساب بلا كلمة مرور من هذه الصفحة.";
                return RedirectToPage("./PersonalData");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!await _userManager.CheckPasswordAsync(user, Input.Password))
            {
                ModelState.AddModelError("Input.Password", "كلمة المرور غير صحيحة.");
                return Page();
            }

            var userId = await _userManager.GetUserIdAsync(user);

            // نُنفّذ خطوات التجهيل والتعطيل ضمن معاملة واحدة (Transaction) حتى لا يُترك الحساب
            // بلا كلمة مرور أو مقفولاً إذا تعذّر أحد التحديثات الوسطى.
            await using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // الحذف النهائي للصف غير ممكن لأن الطلبات والاستشارات مرتبطة بمفتاح أجنبي بالمستخدم،
                // لذلك نعطّل الحساب ونمسح بياناته الشخصية ونستبدل معرّف الدخول.
                var anonymousId = $"deleted-{Guid.NewGuid():N}@deleted.local";
                user.Email = anonymousId;
                user.UserName = anonymousId;
                user.EmailConfirmed = false;
                user.PhoneNumber = null;
                user.PhoneNumberConfirmed = false;
                user.Fname = "حساب";
                user.Lname = "محذوف";
                user.Address = null;
                user.DateOfBirth = null;
                user.Height = null;
                user.Wieght = null;
                user.Photo = null;
                user.Specialization = null;
                user.WhatsApp = null;
                user.Twitter = null;
                user.Instagram = null;
                user.Exp_Years = null;
                user.Active = false;

                await _userManager.SetTwoFactorEnabledAsync(user, false);
                await _userManager.ResetAuthenticatorKeyAsync(user);

                // لا نُبقي كلمة المرور: الحساب المحذوف لا يجب أن يكون قابلاً للدخول بأي حال
                if (await _userManager.HasPasswordAsync(user))
                {
                    await _userManager.RemovePasswordAsync(user);
                }

                // نزيل وسائل الدخول الخارجية والبيانات الشخصية المخزنة كمطالبات
                foreach (var login in await _userManager.GetLoginsAsync(user))
                {
                    await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
                }

                var claims = await _userManager.GetClaimsAsync(user);
                var personalClaims = claims.Where(c =>
                    c.Type is "FirstName" or "LastName" or "Image" or "Specialization" or "UserType");
                foreach (var claim in personalClaims)
                {
                    await _userManager.RemoveClaimAsync(user, claim);
                }

                if (!claims.Any(c => c.Type == "isdisabled" && c.Value == "true"))
                {
                    await _userManager.AddClaimAsync(user, new Claim("isdisabled", "true"));
                }

                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError("فشل تعطيل الحساب {UserId}: {Errors}", userId,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    TempData["StatusMessage"] = "خطأ: تعذّر حذف الحساب، حاول مرة أخرى أو تواصل مع الدعم.";
                    return RedirectToPage("./PersonalData");
                }

                // إبطال كل الجلسات الأخرى للحساب (على أجهزة أخرى) بتغيير بصمة الأمان
                await _userManager.UpdateSecurityStampAsync(user);
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "حدث استثناء أثناء تعطيل الحساب {UserId}.", userId);
                TempData["StatusMessage"] = "خطأ: تعذّر حذف الحساب، حاول مرة أخرى أو تواصل مع الدعم.";
                return RedirectToPage("./PersonalData");
            }

            _logger.LogInformation("تم حذف/تعطيل الحساب {UserId} بطلب صاحبه.", userId);
            await _signInManager.SignOutAsync();

            return RedirectToPage("/Account/AccountDeleted", new { area = "Identity" });
        }
    }
}
