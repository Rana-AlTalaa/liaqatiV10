namespace liaqatiV10.Pages.Home
{
    public class IndexModel : PageModel
    {
        private readonly IRepoArticles _repoArticles;
        private readonly UserManager<User> _userManager;

        public IndexModel(IRepoArticles repoArticles, UserManager<User> userManager)
        {
            _repoArticles = repoArticles;
            _userManager = userManager;
        }

        public List<Article> articles { get; set; } = new();
        public List<User> Users { get; set; } = new();

        public async Task<IActionResult> OnGet()
        {
            // أحدث 3 مقالات مع تصنيفها
            articles = await _repoArticles.GetTopAsync(3);

            // قسم «مدربو لياقتي» يعرض الخبراء النشطين فقط
            Users = (await _userManager.GetUsersForClaimAsync(new Claim(Database.Expert, "true")))
                .Where(u => u.Active != false)
                .Take(3)
                .ToList();

            return Page();
        }

        /// <summary>
        /// يحوّل رابط التواصل إلى رابط http/https آمن فقط قبل وضعه في الوسم.
        /// </summary>
        public static string? SafeSocialUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            url = url.Trim();
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                ? uri.ToString()
                : null;
        }
    }
}
