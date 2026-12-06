#nullable disable

using liaqatiV10.Services;
using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly SecurityAuditService _audit;

        public LogoutModel(SignInManager<User> signInManager, ILogger<LogoutModel> logger, SecurityAuditService audit)
        {
            _signInManager = signInManager;
            _logger = logger;
            _audit = audit;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            _audit.Write("Logout", "Success", userId: User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            // إعادة توجيه حتى يُحدّث المتصفح هوية المستخدم
            return RedirectToPage("/Home/Index", new { area = "" });
        }
    }
}
