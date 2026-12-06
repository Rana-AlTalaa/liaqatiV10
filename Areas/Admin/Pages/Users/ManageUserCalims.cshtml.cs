namespace liaqatiV10.Areas.Admin.Pages.Users
{
    public class ManageUserCalimsModel : PageModel
    {
        private readonly UserManager<User> _UserManager;

        public ManageUserCalimsModel(UserManager<User> userManager)
        {
            _UserManager = userManager;
        }

        public class ClaimVM
        {
            [Required] public string? Type { get; set; }
            [Required] public bool IsActive { get; set; }
        }

        [BindProperty(SupportsGet = true)]
        public string Id { get; set; } = "";

        [BindProperty]
        public ClaimVM ClaimV { get; set; } = new();

        public IEnumerable<Claim> Claims { get; set; } = Enumerable.Empty<Claim>();

        private async Task LoadClaimsAsync(User user)
        {
            Claims = (await _UserManager.GetClaimsAsync(user)).Where(c => Database.AppClaimTypes.Contains(c.Type));
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(Id))
            {
                return RedirectToPage("./Index");
            }
            User? user = await _UserManager.FindByIdAsync(Id);
            if (user == null)
            {
                return NotFound();
            }
            await LoadClaimsAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAddClaimAsync()
        {
            User? user = await _UserManager.FindByIdAsync(Id);
            if (user == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid || ClaimV == null)
            {
                await LoadClaimsAsync(user);
                return Page();
            }

            if (string.IsNullOrEmpty(ClaimV.Type))
            {
                ModelState.AddModelError(nameof(ClaimV.Type), "اختر أحد الصلاحيات من فضلك");
                await LoadClaimsAsync(user);
                return Page();
            }

            var claim = new Claim(ClaimV.Type, ClaimV.IsActive ? "true" : "false");
            var allClaims = await _UserManager.GetClaimsAsync(user);
            if (allClaims.Any(c => c.Type == claim.Type))
            {
                await LoadClaimsAsync(user);
                ModelState.AddModelError(string.Empty, "الصلاحية مضافة مسبقًا");
                return Page();
            }

            var result = await _UserManager.AddClaimAsync(user, claim);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                await LoadClaimsAsync(user);
                return Page();
            }
            return RedirectToPage(new { id = Id });
        }

        public async Task<IActionResult> OnPostEditClaimAsync([Required] string type, [Required] string value)
        {
            User? user = await _UserManager.FindByIdAsync(Id);
            if (user == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var claimNew = new Claim(type, value == "false" ? "true" : "false");
                var claimOld = new Claim(type, value);
                await _UserManager.ReplaceClaimAsync(user, claimOld, claimNew);
            }
            else
            {
                await LoadClaimsAsync(user);
                return Page();
            }
            return RedirectToPage(new { id = Id });
        }

        public async Task<IActionResult> OnPostDeleteClaimAsync([Required] string type, string? value)
        {
            User? user = await _UserManager.FindByIdAsync(Id);
            if (user == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid && value != null)
            {
                var claim = new Claim(type, value);
                await _UserManager.RemoveClaimAsync(user, claim);
            }
            else
            {
                await LoadClaimsAsync(user);
                return Page();
            }
            return RedirectToPage(new { id = Id });
        }
    }
}