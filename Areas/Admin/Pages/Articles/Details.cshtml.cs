using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.Articles
{
    public class DetailsModel : PageModel
    {
        private readonly LiaqatiDBContext _context;

        public DetailsModel(liaqatiV10.Data.LiaqatiDBContext context)
        {
            _context = context;
        }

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
    }
}
