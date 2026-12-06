using liaqatiV10.Services;
using Microsoft.EntityFrameworkCore;

namespace liaqatiV10.Areas.Admin.Pages.Replyconsultations
{
    public class DeleteModel : PageModel
    {
        private readonly LiaqatiDBContext _context;

        public DeleteModel(LiaqatiDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Replyconsultation Replyconsultations { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _context.TblReplyconsultation == null)
            {
                return NotFound();
            }

            var reply = await _context.TblReplyconsultation.FirstOrDefaultAsync(m => m.Id == id);
            if (reply == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, reply.UserId))
            {
                return Forbid();
            }

            Replyconsultations = reply;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _context.TblReplyconsultation == null)
            {
                return NotFound();
            }

            var reply = await _context.TblReplyconsultation.FindAsync(id);
            if (reply == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, reply.UserId))
            {
                return Forbid();
            }

            string? consId = reply.consId;
            _context.TblReplyconsultation.Remove(reply);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index", new { id = consId });
        }
    }
}
