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

        public List<Article> Articles { get; set; }

        // مفضلة المستخدم الحالي (null للزائر غير المسجّل)
        public List<Favorite>? Favorites { get; set; }

        public async Task OnGet()
        {
            Articles = ((List<Article>)await _repoArticles.GetAllAsync()).OrderByDescending(p => p.Id).ToList();

            if (_signInManager.IsSignedIn(User))
            {
                Favorites = await _IRepoFavorite.GetByUserIDAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            }
        }
    }
}
