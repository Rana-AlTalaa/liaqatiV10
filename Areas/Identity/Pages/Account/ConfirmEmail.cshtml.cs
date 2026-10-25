// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this File to you under the MIT license.
#nullable disable

using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace liaqatiV10.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<User> _userManager;

        public ConfirmEmailModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [TempData]
        public string StatusMessage { get; set; }
        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                // لا نكشف وجود/عدم وجود المستخدم
                StatusMessage = "رابط التأكيد غير صالح.";
                return Page();
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, code);
            StatusMessage = result.Succeeded ? "شكرًا لك، تم تأكيد بريدك الإلكتروني بنجاح." : "حدث خطأ أثناء تأكيد بريدك الإلكتروني.";
            return Page();
        }
    }
}
