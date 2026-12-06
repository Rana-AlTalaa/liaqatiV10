using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Replyconsultations
{
    public class EditModel : PageModel
    {
        private readonly UnitOfWork _unitOfWork;

        public EditModel(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [BindProperty]
        public Replyconsultation Replyconsultations { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _unitOfWork.ReplyconsultationRepository == null)
            {
                return NotFound();
            }

            var reply = _unitOfWork.ReplyconsultationRepository.GetByID(id);
            if (reply == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, reply.UserId))
            {
                return Forbid();
            }

            Replyconsultations = reply;
            await Task.CompletedTask;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Replyconsultations?.Id))
            {
                return NotFound();
            }

            var existing = _unitOfWork.ReplyconsultationRepository.GetByID(Replyconsultations.Id);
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
                Replyconsultations.consId = existing.consId;
                return Page();
            }

            existing.Reply = Replyconsultations.Reply;
            _unitOfWork.ReplyconsultationRepository.Update(existing);
            _unitOfWork.Save();

            await Task.CompletedTask;
            return RedirectToPage("./Index", new { id = existing.consId });
        }
    }
}
