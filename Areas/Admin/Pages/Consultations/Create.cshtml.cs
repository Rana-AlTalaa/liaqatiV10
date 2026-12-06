#nullable disable
using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Consultations
{
    public class CreateModel : PageModel
    {
        private readonly IRepoConsultation _IRepoConsultation;
        private readonly IRepoCategory _IRepoCategory;

        public CreateModel(IRepoConsultation repoConsultation, IRepoCategory iRepoCategory)
        {
            _IRepoConsultation = repoConsultation;
            _IRepoCategory = iRepoCategory;
        }

        public SelectList CategoriesSelect { get; set; }

        private async Task LoadCategoriesAsync()
        {
            string targetName = Database.GetListOfTargets()[nameof(Consultation)];
            var cats = (await _IRepoCategory.GetAllAsync())
                .Where(c => c.Target == targetName || c.Target == nameof(Consultation))
                .ToList();
            CategoriesSelect = new SelectList(cats, nameof(Category.Id), nameof(Category.Name));
        }

        public async Task<IActionResult> OnGet()
        {
            await LoadCategoriesAsync();
            return Page();
        }

        [BindProperty]
        public Consultation Consultations { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            Consultations.Id = CommonMethods.Id_Guid();
            Consultations.UserId = AdminAccess.CurrentUserId(User);

            if (string.IsNullOrWhiteSpace(Consultations.CategoryId) || Consultations.CategoryId == "-1")
            {
                ModelState.AddModelError("Consultations.CategoryId", "يرجى اختيار التصنيف");
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            await _IRepoConsultation.AddEntityAsync(Consultations);
            return RedirectToPage("./Index");
        }
    }
}
