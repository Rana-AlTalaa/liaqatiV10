using liaqatiV10.Services;
using Microsoft.EntityFrameworkCore;

namespace liaqatiV10.Areas.Admin.Pages.Consultations
{
    public class DeleteModel : PageModel
    {
        private readonly LiaqatiDBContext _context;

        public DeleteModel(LiaqatiDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Consultation Consultations { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _context.TblConsultation == null)
            {
                return NotFound();
            }

            var consultation = await _context.TblConsultation.Include(c => c.Category).FirstOrDefaultAsync(m => m.Id == id);
            if (consultation == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, consultation.UserId))
            {
                return Forbid();
            }

            Consultations = consultation;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _context.TblConsultation == null)
            {
                return NotFound();
            }

            var consultation = await _context.TblConsultation.FindAsync(id);
            if (consultation == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, consultation.UserId))
            {
                return Forbid();
            }

            Consultations = consultation;
            _context.TblConsultation.Remove(Consultations);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
