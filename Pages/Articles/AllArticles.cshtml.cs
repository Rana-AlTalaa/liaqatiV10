using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace liaqatiV10.Pages.Articles
{
    [AllowAnonymous]
    public class AllArticlesModel : PageModel
    {

        readonly IRepoArticles _repoArticles;
        readonly IRepoFavorite _IRepoFavorite;
        private readonly SignInManager<User> _signInManager;

        public AllArticlesModel(IRepoArticles repoArticles, IRepoFavorite iRepoFavorite, SignInManager<User> signInManager)
        {
            _repoArticles = repoArticles;
            _IRepoFavorite = iRepoFavorite;
            _signInManager = signInManager;
        }

        public List<Article> Articles { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTearm { get; set; }

        // مفضلة المستخدم الحالي (null للزائر غير المسجّل)
        public List<Favorite>? Favorites { get; set; }

        public async Task OnGet()
        {
            var query = (await _repoArticles.GetAllAsync()).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchTearm))
            {
                var term = SearchTearm.Trim();
                query = query.Where(a =>
                    (a.Title != null && a.Title.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (a.Description != null && a.Description.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (a.Category?.Name != null && a.Category.Name.Contains(term, StringComparison.OrdinalIgnoreCase)));
            }

            Articles = query.OrderByDescending(p => p.CreatedDate ?? DateTime.MinValue).ToList();

            if (_signInManager.IsSignedIn(User))
            {
                Favorites = await _IRepoFavorite.GetByUserIDAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            }
        }
    }
}
