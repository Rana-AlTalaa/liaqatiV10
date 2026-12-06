#nullable disable

using liaqatiV10.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    public class ChangePasswordModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly SecurityAuditService _audit;

        public ChangePasswordModel(UserManager<User> userManager, SignInManager<User> signInManager,
            SecurityAuditService audit)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _audit = audit;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "كلمة المرور الحالية مطلوبة")]
            [DataType(DataType.Password)]
            [Display(Name = "كلمة المرور الحالية")]
            public string CurrentPassword { get; set; }

            [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
            [StringLength(100, MinimumLength = 10, ErrorMessage = "كلمة المرور يجب أن تكون بين 10 و100 حرف")]
            [DataType(DataType.Password)]
            [Display(Name = "كلمة المرور الجديدة")]
            public string NewPassword { get; set; }

            [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
            [DataType(DataType.Password)]
            [Display(Name = "تأكيد كلمة المرور")]
            [Compare(nameof(NewPassword), ErrorMessage = "كلمتا المرور غير متطابقتين")]
            public string ConfirmPassword { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user == null ? Challenge() : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (Input.CurrentPassword == Input.NewPassword)
            {
                ModelState.AddModelError(string.Empty, "كلمة المرور الجديدة يجب أن تختلف عن الحالية.");
                return Page();
            }

            var result = await _userManager.ChangePasswordAsync(user, Input.CurrentPassword, Input.NewPassword);
            if (!result.Succeeded)
            {
                _audit.Write("PasswordChange", "Fail", userId: await _userManager.GetUserIdAsync(user),
                    details: string.Join(",", result.Errors.Select(e => e.Code)));
                foreach (var message in result.Errors.Select(IdentityErrorTranslator.Translate).Distinct())
                {
                    ModelState.AddModelError(string.Empty, message);
                }
                return Page();
            }

            _audit.Write("PasswordChange", "Success", userId: await _userManager.GetUserIdAsync(user), email: user.Email);
            await _signInManager.RefreshSignInAsync(user);
            TempData["StatusMessage"] = "تم تحديث كلمة المرور بنجاح.";
            return RedirectToPage();
        }
    }
}
