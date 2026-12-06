using Microsoft.EntityFrameworkCore;

namespace liaqatiV10.Areas.Admin.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly LiaqatiDBContext _context;

        public EditModel(LiaqatiDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var order = await _context.TblOrder
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            Order = order;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existing = await _context.TblOrder.FindAsync(Order.Id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.TotalPrice = Order.TotalPrice;
            existing.DiscountCode = Order.DiscountCode;
            existing.OrderStatus = Order.OrderStatus;

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
