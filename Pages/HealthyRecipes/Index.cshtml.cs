namespace liaqatiV10.Pages.HealthyRecipes
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        public IndexModel()
        {
            DietaryType = Database.GetListOfDietaryType().Select(b => b.Value).ToList();
            MealType = Database.GetListOfMealType().Select(b => b.Value).ToList();
        }

        public List<string> DietaryType { get; set; }
        public List<string> MealType { get; set; }
        public IEnumerable<SelectListItem> SortList { get; set; } = new List<SelectListItem> {
            new SelectListItem(){Value="MaxRatePercentage",Text="الأعلى تقييما"},
            new SelectListItem(){Value="MinRatePercentage",Text="الأقل تقييما"},
        };

        [BindProperty(SupportsGet = true)]
        public HealthyRecipeQueryParamters queryParameters { get; set; }

        public void OnGet()
        {
        }
    }
}
