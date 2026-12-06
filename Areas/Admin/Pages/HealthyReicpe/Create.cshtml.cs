using liaqatiV10.Services.CustomValidation;
using liaqatiV10.Services.CustomValidationAttribute;

namespace liaqatiV10.Pages.HealthyReicpe
{
    public class CreateHealthyModel : PageModel
    {
        private readonly IRepoHealthyRecipe _repoHealthyRecipe;
        private readonly IFormFileMang _IFormFileMang;
        private readonly IRepoFiles _RepoFiles;
        public CreateHealthyModel(IRepoHealthyRecipe repoHealthyRecipe, IFormFileMang iFormFileMang, IRepoFiles repoFiles)
        {

            _repoHealthyRecipe = repoHealthyRecipe;
            _IFormFileMang = iFormFileMang;
            _RepoFiles = repoFiles;
        }
        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> DietaryTypeStatusList { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> MealTypeTypeStatusList { get; set; }

        [BindProperty]
        public HealthyRecipe HealthyRecipes { get; set; }

        [AllowedExtensionsMulti(new string[] { ".png", ".jpg" }, ErrorMessage = " نوع الملف يجب أن يكون jpg , png  ")]
        [FilesMaxSizeMulti(maxFileSize: 1024 * 1024 * 2, "حجم الملف يزيد عن 2 ميغا بايت")]
        [BindProperty, Required(ErrorMessage = "أضف صورة واحدة على الأقل"), Display(Name = "أصف صور المنتج")]
        public IFormFileCollection Images { get; set; }

        private void LoadSelections()
        {
            DietaryTypeStatusList = Database.GetListOfDietaryType();
            MealTypeTypeStatusList = Database.GetListOfMealType();
        }

        public IActionResult OnGet()
        {
            LoadSelections();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadSelections();
                return Page();
            }

            HealthyRecipes.Id = CommonMethods.Id_Guid();

            if (!DietaryTypeStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("HealthyRecipes.DietaryType", "حدد نوعا غذائيا واحدا على الأقل");
                LoadSelections();
                return Page();
            }
            if (!MealTypeTypeStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("HealthyRecipes.MealType", " حدد نوعا  واحدا على الأقل للوجبة");
                LoadSelections();
                return Page();
            }
            HealthyRecipes.DietaryType = string.Join(',', DietaryTypeStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));
            HealthyRecipes.MealType = string.Join(',', MealTypeTypeStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));

            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid is not null)
            {
                HealthyRecipes.UserId = userid;
            }
            List<Files> ImagesPaths = new();
            foreach (var item in Images)
            {
                ImagesPaths.Add(new Files() { Id = CommonMethods.Id_Guid(), HealthyId = HealthyRecipes.Id, Path = await _IFormFileMang.Upload(item, "images", "HealthyRecipes") });
            }
            if (ImagesPaths.Count > 0)
            {
                HealthyRecipes.Image = ImagesPaths[0].Path;
            }

            await _repoHealthyRecipe.AddEntityAsync(HealthyRecipes);
            if (ImagesPaths.Count > 0)
            {
                await _RepoFiles.AddRangeOfFiles(ImagesPaths);
                await _RepoFiles.SaveAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}
