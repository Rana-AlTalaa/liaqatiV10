using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.Experts
{
    public class ExpertProfileModel : PageModel
    {
        private readonly IRepoUser repoUser;
        private readonly IRepoHealthyRecipe repoHealthy;
        private readonly IRepoMealPlans repoMeal;
        private readonly IRepoProgram repoProgram;
        private readonly IRepoExercise repoExercise;
        private readonly UserManager<User> userManager;

        public ExpertProfileModel(IRepoUser repoUser, IRepoHealthyRecipe repoHealthy, IRepoMealPlans repoMeal,
            IRepoProgram repoProgram, IRepoExercise repoExercise, UserManager<User> userManager)
        {
            this.repoUser = repoUser;
            this.repoHealthy = repoHealthy;
            this.repoMeal = repoMeal;
            this.repoProgram = repoProgram;
            this.repoExercise = repoExercise;
            this.userManager = userManager;
        }

        public User? Expert { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? id { get; set; }

        public List<MealPlans> meal { get; set; } = new();
        public List<Exercise> exercises { get; set; } = new();
        public List<HealthyRecipe> healthyRecipes { get; set; } = new();
        public List<SportsProgram> sport { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToPage("/Experts/Index");
            }

            Expert = await repoUser.GetByIDAsync(id);

            // البروفايل عام للخبراء فقط: لا نعرض بيانات مستخدم عادي بمعرّفه، ولا حساباً معطّلاً/محذوفاً (Active = false)
            if (Expert is null || Expert.Active == false || !await IsExpertAsync(Expert))
            {
                Expert = null;
                return RedirectToPage("/Experts/Index");
            }

            meal = await repoMeal.GetbyUserId(id);
            sport = await repoProgram.GetbyUserId(id);
            exercises = await repoExercise.GetbyUserId(id);
            healthyRecipes = await repoHealthy.GetbyUserId(id);

            return Page();
        }

        private async Task<bool> IsExpertAsync(User user)
        {
            var claims = await userManager.GetClaimsAsync(user);
            return claims.Any(c => c.Type == Database.Expert && c.Value == "true");
        }

        /// <summary>
        /// يحوّل رابطاً نصياً إلى رابط مطلق http/https فقط، حتى لا يُحقن javascript: أو رابط غير صالح في الوسوم.
        /// </summary>
        public static string? SafeUrl(string? url)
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
