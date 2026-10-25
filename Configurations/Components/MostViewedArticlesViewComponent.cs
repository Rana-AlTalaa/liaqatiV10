using liaqatiV10.Services.Repositories;

namespace liaqatiV10.Components
{
    public class MostViewedArticlesViewComponent : ViewComponent
    {
        private readonly IRepoArticles _articleRepo;
        public MostViewedArticlesViewComponent(IRepoArticles articleRepo)
        {
            _articleRepo = articleRepo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Article>? ListOfArticle = (await _articleRepo.GetAllAsync()).OrderByDescending(article => article.ViewsNumber).Take(4).ToList();
            return View(ListOfArticle);
        }

    }
}
