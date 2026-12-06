#nullable disable

namespace liaqatiV10.Pages.Favorites
{
    public class IndexModel : PageModel
    {
        readonly IRepoFavorite _repoFavorite;
        readonly IRepoService _repoService;
        readonly IRepoProducts _repoProduct;
        readonly IRepoHealthyRecipe _repoHealthyRecipe;
        readonly IRepoExercise _repoExercise;
        readonly IRepoArticles _repoArticles;

        public IndexModel(
            IRepoFavorite repoFavorite,
            IRepoService repoService,
            IRepoProducts repoProduct,
            IRepoHealthyRecipe repoHealthyRecipe,
            IRepoExercise repoExercise,
            IRepoArticles repoArticles)
        {
            _repoFavorite = repoFavorite;
            _repoService = repoService;
            _repoProduct = repoProduct;
            _repoExercise = repoExercise;
            _repoHealthyRecipe = repoHealthyRecipe;
            _repoArticles = repoArticles;
        }

        [BindProperty(SupportsGet = true)]
        public List<VmFavorite> Services { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public List<ProductVM> Products { get; set; }

        [BindProperty(SupportsGet = true)]
        public string returnUrl { get; set; }

        public QueryPageResult<VmFavorite> QueryPageResult { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public FavoritesQueryParamters Parameters { get; set; } = new();

        public async Task<IActionResult> OnGet(string ids)
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id is null)
            {
                return Challenge();
            }

            List<Favorite> list = await _repoFavorite.GetByUserIDAsync(id);

            if (list is not null)
            {
                foreach (Favorite item in list)
                {
                    if (item is null) continue;

                    if (item.ServicesId is not null)
                    {
                        Service servies = await _repoService.GetByIDAsync(item.ServicesId);
                        if (servies is not null)
                        {
                            string detailsUrl = item.Type switch
                            {
                                "نظام رياضي" => $"/SportProgram/ProgramDetails?id={servies.Id}",
                                "نظام غذائي" => $"/MealPlan/MealPlanDetails?id={servies.Id}",
                                _ => $"/Products/ProductDetails/{servies.Id}"
                            };
                            Services.Add(new VmFavorite
                            {
                                Id = servies.Id,
                                Price = servies.Price,
                                imgUrl = servies.Image,
                                Title = servies.Title,
                                Type = item.Type ?? "منتجات",
                                DetailsUrl = detailsUrl,
                                IsService = true
                            });
                        }
                    }

                    if (item.HealthyRecipeId is not null)
                    {
                        HealthyRecipe healthyRecipe = await _repoHealthyRecipe.GetByIDAsync(item.HealthyRecipeId);
                        if (healthyRecipe is not null)
                        {
                            Services.Add(new VmFavorite
                            {
                                Id = healthyRecipe.Id,
                                Title = healthyRecipe.Title,
                                imgUrl = healthyRecipe.Image,
                                Price = healthyRecipe.Price,
                                Type = "وصفات",
                                DetailsUrl = $"/HealthyRecipes/HealthyRecipesDetiles/{healthyRecipe.Id}",
                                IsService = false
                            });
                        }
                    }

                    if (item.ExerciseId is not null)
                    {
                        Exercise exercise = await _repoExercise.GetByIDAsync(item.ExerciseId);
                        if (exercise is not null)
                        {
                            Services.Add(new VmFavorite
                            {
                                Id = exercise.Id,
                                Title = exercise.Title,
                                imgUrl = exercise.Image,
                                Price = exercise.Price,
                                Type = "تمارين",
                                DetailsUrl = $"/Exercises/ExercisesDetiles/{exercise.Id}",
                                IsService = false
                            });
                        }
                    }

                    if (item.ArticleId is not null)
                    {
                        Article article = await _repoArticles.GetByIDAsync(item.ArticleId);
                        if (article is not null)
                        {
                            Services.Add(new VmFavorite
                            {
                                Id = article.Id,
                                Title = article.Title,
                                imgUrl = article.Image,
                                Price = 0,
                                Type = "مقالات",
                                DetailsUrl = $"/Articles/ArticleDetail?id={article.Id}",
                                IsService = false
                            });
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Parameters.SearchTearm))
                {
                    var term = Parameters.SearchTearm.ToLower().Trim();
                    Services = Services.Where(p => p.Title != null && p.Title.ToLower().Contains(term)).ToList();
                }

                QueryPageResult = CommonMethods.GetPageResult(Services.AsQueryable(), Parameters);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostRemoveFavorite(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            await _repoFavorite.DeleteFavoriteAsync(id, userId);

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            {
                returnUrl = Url.Content("~/Favorites");
            }
            return LocalRedirect(returnUrl);
        }
    }
}
