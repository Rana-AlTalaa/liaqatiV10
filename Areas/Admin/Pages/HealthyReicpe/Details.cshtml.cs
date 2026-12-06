namespace liaqatiV10.Areas.Admin.Pages.HealthyReicpe
{
    public class DetailsModel : PageModel
    {
        private readonly IRepoHealthyRecipe _repoHealthyRecipe;

        public DetailsModel(IRepoHealthyRecipe repoHealthyRecipe)
        {
            _repoHealthyRecipe = repoHealthyRecipe;
        }

        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public string[]? PreparationMethod { get; set; }
        public HealthyRecipe? HealthyRecipe { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            HealthyRecipe = await _repoHealthyRecipe.GetByIDAsync(id);
            if (HealthyRecipe == null)
            {
                return NotFound();
            }

            if (!AdminAccess.CanManage(User, HealthyRecipe.UserId))
            {
                return Forbid();
            }

            PreparationMethod = HealthyRecipe.PreparationMethod?.Split(',', StringSplitOptions.RemoveEmptyEntries);
            string[]? IngredientsAsStrings = HealthyRecipe.Ingredients?.Trim().Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

            if (IngredientsAsStrings != null)
            {
                foreach (var line in IngredientsAsStrings)
                {
                    string[] IngredientItem = line.Split(',');
                    if (IngredientItem.Length >= 3)
                    {
                        int.TryParse(IngredientItem[1].Trim(), out int qty);
                        Ingredients.Add(new Ingredient
                        {
                            Name = IngredientItem[0].Trim(),
                            Quantity = qty,
                            Unit = IngredientItem[2].Trim()
                        });
                    }
                    else if (IngredientItem.Length > 0)
                    {
                        Ingredients.Add(new Ingredient
                        {
                            Name = IngredientItem[0].Trim(),
                            Quantity = 0,
                            Unit = IngredientItem.Length > 1 ? IngredientItem[1].Trim() : string.Empty
                        });
                    }
                }
            }

            return Page();
        }

        public class Ingredient
        {
            public string? Name { get; set; }
            public int Quantity { get; set; }
            public string? Unit { get; set; }
        }
    }
}