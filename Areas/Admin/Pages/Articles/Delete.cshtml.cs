using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.Articles
{
    public class DeleteModel : PageModel
    {
        private readonly liaqatiV10.Data.LiaqatiDBContext _context;

        public DeleteModel(liaqatiV10.Data.LiaqatiDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Article Articles { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null || _context.TblArticles == null)
            {
                return NotFound();
            }

            var articles = await _context.TblArticles.Include(a => a.Category).FirstOrDefaultAsync(m => m.Id == id);

            if (articles == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, articles.UserId))
            {
                return Forbid();
            }
            Articles = articles;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? id)
        {
            if (id == null || _context.TblArticles == null)
            {
                return NotFound();
            }
            var articles = await _context.TblArticles.FindAsync(id);
            if (articles == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, articles.UserId))
            {
                return Forbid();
            }

            Articles = articles;
            _context.TblArticles.Remove(Articles);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
