using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.Errors
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        public string? ErrorCode { get; set; }

        public void OnGet(string? statusCode)
        {
            ErrorCode = statusCode;
        }
    }
}
