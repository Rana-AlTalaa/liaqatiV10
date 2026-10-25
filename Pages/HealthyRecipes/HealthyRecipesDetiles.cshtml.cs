#nullable disable
namespace liaqatiV10.Pages.HealthyRecipes
{
    public class HealthyRecipesDetilesModel : PageModel
    {
        private readonly IRepoHealthyRecipe _repoHealthy;
        private readonly IRepoFiles _repoFiles;
        private readonly LiaqatiDBContext _context;


        public HealthyRecipesDetilesModel(IRepoHealthyRecipe repoHealthy, IRepoFiles repoFiles, LiaqatiDBContext context)
        {
            _repoHealthy = repoHealthy;
            _repoFiles = repoFiles;
            _context = context;
        }

        public HealthyRecipe HealthyRecipe { get; set; }

        // تقييمات هذه الوصفة فقط
        public List<Rate> recipeRates { get; set; } = new();
        public bool CanRate { get; set; }

        [BindProperty]
        public int NewRateReview { get; set; }
        public string Message { get; set; }
        public List<Files> Files { get; set; }

        public string[] Ingredent { get; set; }
        public string[] PreparationMethod { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id != null)
            {
                HealthyRecipe = await _repoHealthy.GetByIDAsync(id);
                if (HealthyRecipe is null)
                {
                    return NotFound();
                }
                if (HealthyRecipe.Ingredients is not null)
                {
                    Ingredent = HealthyRecipe.Ingredients.Split('\n');
                }
                if (HealthyRecipe.PreparationMethod is not null)
                {
                    PreparationMethod = HealthyRecipe.PreparationMethod.Split(',');
                }
                //   string [] Ingredent = HealthyRecipe..Split(',');

                Files = (await _repoFiles.GetByHealthyRecipesIDAsync(id));

                // تقييمات هذه الوصفة فقط
                recipeRates = await _context.TblRate
                    .Where(r => r.HealthyRecipeId == id)
                    .OrderByDescending(r => r.review_date)
                    .ToListAsync();

                CanRate = User.Identity?.IsAuthenticated == true;

            }
            return Page();
        }

        public async Task<IActionResult> OnPostAddRateAsync(string id)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            if (id != null && NewRateReview >= 1 && NewRateReview <= 5)
            {
                var rate = new Rate
                {
                    Id = Guid.NewGuid().ToString(),
                    type = "وصفات",
                    Review = NewRateReview,
                    review_date = DateTime.Now,
                    HealthyRecipeId = id
                };

                await _context.TblRate.AddAsync(rate);

                // إعادة حساب متوسط التقييم للوصفة (نجوم 1-5 => نسبة 0-100)
                var reviews = await _context.TblRate
                    .Where(r => r.HealthyRecipeId == id)
                    .Select(r => r.Review)
                    .ToListAsync();
                var allReviews = reviews.Concat(new[] { rate.Review });
                var recipe = await _repoHealthy.GetByIDAsync(id);
                if (recipe != null)
                {
                    recipe.RatePercentage = allReviews.Average() * 20;
                    _context.TblHealthyRecipe.Update(recipe);
                }

                await _context.SaveChangesAsync();

                TempData["RateSuccess"] = true;
            }
            else
            {
                TempData["RateError"] = "اختر عدد النجوم أولاً.";
            }

            return RedirectToPage(new { id });
        }
    }
}
