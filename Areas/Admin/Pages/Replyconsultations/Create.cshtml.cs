using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Replyconsultations
{
    public class CreateModel : PageModel
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IRepoConsultation _repoConsultation;

        public CreateModel(UnitOfWork unitOfWork, IRepoConsultation repoConsultation)
        {
            _unitOfWork = unitOfWork;
            _repoConsultation = repoConsultation;
        }

        [BindProperty]
        public Replyconsultation Replyconsultations { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Id { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToPage("/Consultations/Index");
            }

            var consultation = await _repoConsultation.GetByIDAsync(Id);
            if (consultation == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                ModelState.AddModelError(string.Empty, "معرّف الاستشارة غير صالح.");
                return Page();
            }

            var consultation = await _repoConsultation.GetByIDAsync(Id);
            if (consultation == null)
            {
                return NotFound();
            }

            Replyconsultations.Id = CommonMethods.Id_Guid();
            Replyconsultations.consId = Id;
            Replyconsultations.UserId = AdminAccess.CurrentUserId(User);

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _unitOfWork.ReplyconsultationRepository.Insert(Replyconsultations);
            _unitOfWork.Save();

            return RedirectToPage("./Index", new { id = Id });
        }
    }
}
