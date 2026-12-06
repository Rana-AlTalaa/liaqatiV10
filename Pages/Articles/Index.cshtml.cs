namespace liaqatiV10.Pages.Articles
{
    [AllowAnonymous]

    public class IndexModel : PageModel
    {
        readonly IRepoArticles _repoArticles;
        readonly IRepoFavorite _IRepoFavorite;
        private readonly SignInManager<User> _signInManager;


        public IndexModel(IRepoArticles repoArticles, IRepoFavorite iRepoFavorite, SignInManager<User> signInManager)
        {
            _repoArticles = repoArticles;
            _IRepoFavorite = iRepoFavorite;
            _signInManager = signInManager;
        }

        [BindProperty(SupportsGet = true)]
        public List<Article> Articles { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<Article> AllArticles { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<Favorite> Favorites { get; set; }

        public List<VmArticles> articlesList { get; set; } = new List<VmArticles>();


        public async Task<IActionResult> OnGet(string? SearchTearm)
        {
            if (!string.IsNullOrWhiteSpace(SearchTearm))
            {
                return RedirectToPage("/Articles/AllArticles", new { SearchTearm = SearchTearm.Trim() });
            }

            var all = (await _repoArticles.GetAllAsync()).ToList();
            Articles = all.OrderByDescending(p => p.CreatedDate ?? DateTime.MinValue).Take(6).ToList();
            AllArticles = all.Take(4).ToList();

            bool isSignedIn = _signInManager.IsSignedIn(User);
            HashSet<string?> favArticleIds = new();
            if (isSignedIn)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Favorites = string.IsNullOrEmpty(userId)
                    ? new List<Favorite>()
                    : await _IRepoFavorite.GetByUserIDAsync(userId) ?? new List<Favorite>();
                favArticleIds = Favorites.Where(p => p.ArticleId != null).Select(p => p.ArticleId).ToHashSet();
            }

            foreach (Article article in Articles)
            {
                articlesList.Add(new VmArticles
                {
                    Id = article.Id,
                    Title = article.Title,
                    Image = article.Image,
                    CreatedDate = article.CreatedDate,
                    ViewsNumber = article.ViewsNumber,
                    LikesNumber = article.LikesNumber,
                    avgReading = article.avgReading,
                    Description = article.Description,
                    CategoryId = article.CategoryId,
                    CategoryName = article.Category?.Name,
                    IsFavorite = !isSignedIn ? 0 : (favArticleIds.Contains(article.Id) ? 2 : 1)
                });
            }

            return Page();
        }

    }
}