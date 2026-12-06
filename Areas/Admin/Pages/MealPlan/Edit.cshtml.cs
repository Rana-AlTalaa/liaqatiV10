namespace liaqatiV10.Pages.MealPlan
{
    public class EditModel : PageModel
    {
        private readonly IRepoMealPlans _repoMealPlans;
        private readonly IRepoHealthyRecipe _repoHealthyRecipe;
        private readonly IRepoCategory _repoCategory;
        private readonly IRepoMeal_Healthy _repoMeal_Healthy;
        private readonly LiaqatiDBContext _context;

        public EditModel(IRepoMealPlans repoMealPlans, IRepoCategory repoCategory, IRepoHealthyRecipe repoHealthyRecipe, IRepoMeal_Healthy repoMeal_Healthy, LiaqatiDBContext context)
        {
            _repoMealPlans = repoMealPlans;
            _repoCategory = repoCategory;
            _repoHealthyRecipe = repoHealthyRecipe;
            _repoMeal_Healthy = repoMeal_Healthy;
            _context = context;
        }
        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> DietaryTypeStatusList { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> MealTypeTypeStatusList { get; set; }
        public SelectList CatogeryName { get; set; }


        [BindProperty(SupportsGet = true)]
        public MealPlans MealPlans { get; set; }


        [BindProperty(SupportsGet = true)]
        public Meal_Healthy Meal_Healthy { get; set; }

        public List<SelectListItem> HealthyName { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<VmCheckBox> lstCheckBox { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<VmCheckBox> lstCheckBoxDietaryType { get; set; }

        public List<string> MealType { get; set; } = Database.GetListOfMealType().Select(b => b.Value).ToList();
        public List<string> DietaryType { get; set; } = Database.GetListOfDietaryType().Select(b => b.Value).ToList();







        public async Task<HealthyRecipe?> getHealthy(string id)
        {
            var Healthy = await _repoHealthyRecipe.GetByIDAsync(id);

            return Healthy;
        }






        private async Task LoadEditLookupsAsync()
        {
            var arabicTarget = Database.GetListOfTargets()[nameof(MealPlans)];
            CatogeryName = new SelectList(
                (await _repoCategory.GetAllAsync()).Where(c => c.Target == arabicTarget || c.Target == nameof(MealPlans)),
                nameof(Category.Id), nameof(Category.Name));

            HealthyName = (await _repoHealthyRecipe.GetAllAsync() ?? Enumerable.Empty<HealthyRecipe>()).Select(a =>
                new SelectListItem { Value = a.Id?.ToString() ?? string.Empty, Text = a.Title }).ToList();
        }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meal = await _repoMealPlans.GetByIDAsync(id);
            if (meal == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, meal.Services?.UserId))
            {
                return Forbid();
            }

            MealPlans = meal;
            DietaryTypeStatusList = Database.GetListOfDietaryType();
            MealTypeTypeStatusList = Database.GetListOfMealType();
            await LoadEditLookupsAsync();

            foreach (var item in DietaryTypeStatusList)
            {
                if (MealPlans.DietaryType != null && MealPlans.DietaryType.Contains(item.Value))
                {
                    item.Selected = true;
                }
            }

            foreach (var item in MealTypeTypeStatusList)
            {
                if (MealPlans.MealType != null && MealPlans.MealType.Contains(item.Value))
                {
                    item.Selected = true;
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (string.IsNullOrEmpty(MealPlans?.Id))
            {
                return NotFound();
            }

            var item = await _repoMealPlans.GetByIDAsync(MealPlans.Id);
            if (item is null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, item.Services?.UserId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await LoadEditLookupsAsync();
                DietaryTypeStatusList ??= Database.GetListOfDietaryType();
                MealTypeTypeStatusList ??= Database.GetListOfMealType();
                return Page();
            }
            if (!DietaryTypeStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("MealPlans.DietaryType", "حدد نوعا غذائيا واحدا على الأقل");
                await LoadEditLookupsAsync();
                return Page();
            }
            if (!MealTypeTypeStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("MealPlans.MealType", "حدد نوعا واحدا على الأقل للوجبة");
                await LoadEditLookupsAsync();
                return Page();
            }

            item.Services!.Title = MealPlans.Services!.Title;
            item.Services.Price = MealPlans.Services.Price;
            item.Services.Description = MealPlans.Services.Description;
            item.Length = MealPlans.Length;
            item.AvgRecipeTime = MealPlans.AvgRecipeTime;
            item.MealType = string.Join(',', MealTypeTypeStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));
            item.DietaryType = string.Join(',', DietaryTypeStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));

            await _repoMealPlans.UpdateEntityAsync(item);

            return RedirectToPage("./Index");
        }

        public async Task<IActionResult> OnPostAddSystemAsync(string? id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            MealPlans? sports = await _repoMealPlans.GetByIDAsync(id);
            if (sports == null) return NotFound();
            if (!AdminAccess.CanManage(User, sports.Services?.UserId)) return Forbid();

            List<Meal_Healthy> list = await _context.TblMeal_Healthy
                .Where(x => x.MealPlansId == id)
                .ToListAsync();

            MealPlans = sports;
            MealPlans.Meal_Healthy = list;
            DietaryTypeStatusList = Database.GetListOfDietaryType();
            MealTypeTypeStatusList = Database.GetListOfMealType();
            await LoadEditLookupsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteMealHealthy(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Meal_Healthy? x = await _repoMeal_Healthy.GetByIDAsync(id);
            if (x == null) return NotFound();

            MealPlans? sport = await _repoMealPlans.GetByIDAsync(x.MealPlansId ?? "");
            if (sport == null) return NotFound();
            if (!AdminAccess.CanManage(User, sport.Services?.UserId)) return Forbid();

            await _repoMeal_Healthy.DeleteEntityAsync(id);
            await _repoMealPlans.SaveAsync();

            return RedirectToPage("Edit", new { id = sport.Id });
        }

        public async Task<IActionResult> OnPostEditMealHealthy()
        {
            if (string.IsNullOrEmpty(Meal_Healthy?.Id)) return NotFound();
            Meal_Healthy? Meal_Health = await _repoMeal_Healthy.GetByIDAsync(Meal_Healthy.Id);
            if (Meal_Health == null) return NotFound();

            MealPlans? sport = await _repoMealPlans.GetByIDAsync(Meal_Health.MealPlansId ?? "");
            if (sport != null && !AdminAccess.CanManage(User, sport.Services?.UserId)) return Forbid();

            Meal_Health.Day = Meal_Healthy.Day;
            Meal_Health.Week = Meal_Healthy.Week;
            Meal_Health.HealthyRecdpeId = Meal_Healthy.HealthyRecdpeId;

            await _repoMeal_Healthy.UpdateEntityAsync(Meal_Health);
            await _repoMealPlans.SaveAsync();

            return RedirectToPage("Edit", new { id = Meal_Health.MealPlansId });
        }



    }
}
