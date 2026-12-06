using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.Orders
{
    public class IndexModel : PageModel
    {
        readonly IRepoOrder _repoOrder;
        readonly IRepoCart _repoCart;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;

        public IndexModel(IRepoOrder repoOrder, IRepoCart repoCart, IHttpContextAccessor httpContextAccessor, UserManager<User> userManager)
        {
            _repoOrder = repoOrder;
            _repoCart = repoCart;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public List<Order> Orders { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public List<string> titles { get; set; } = new();

        public async Task<IActionResult> OnGet()
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            string? userId = principal != null ? _userManager.GetUserId(principal) : null;
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            Orders = (await _repoOrder.GetAllAsync())
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.OrderDate)
                .ToList();

            return Page();
        }
    }
}
