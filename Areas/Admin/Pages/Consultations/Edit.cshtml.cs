#nullable disable
using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Consultations
{
    public class EditModel : PageModel
    {
        private readonly IRepoConsultation _IRepoConsultation;
        private readonly IRepoCategory _IRepoCategory;

        public EditModel(IRepoConsultation iRepoConsultation, IRepoCategory iRepoCategory)
        {
            _IRepoConsultation = iRepoConsultation;
            _IRepoCategory = iRepoCategory;
        }

        [BindProperty]
        public Consultation Consultations { get; set; } = default!;
        public SelectList CategoriesSelect { get; set; }

        private async Task LoadCategoriesAsync()
        {
            string targetName = Database.GetListOfTargets()[nameof(Consultation)];
            var cats = (await _IRepoCategory.GetAllAsync())
                .Where(c => c.Target == targetName || c.Target == nameof(Consultation))
                .ToList();
            CategoriesSelect = new SelectList(cats, nameof(Category.Id), nameof(Category.Name));
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || _IRepoConsultation == null)
            {
                return NotFound();
            }

            var consultation = await _IRepoConsultation.GetByIDAsync(id);
            if (consultation == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, consultation.UserId))
            {
                return Forbid();
            }

            await LoadCategoriesAsync();
            Consultations = consultation;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Consultations?.Id))
            {
                return NotFound();
            }

            var existing = await _IRepoConsultation.GetByIDAsync(Consultations.Id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.UserId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            existing.Title = Consultations.Title;
            existing.Description = Consultations.Description;
            existing.CategoryId = Consultations.CategoryId;

            await _IRepoConsultation.UpdateEntityAsync(existing);
            return RedirectToPage("./Index");
        }
    }
}
