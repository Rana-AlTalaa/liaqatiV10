namespace liaqatiV10.Areas.Admin.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly IRepoOrder _repoOrder;

        public CreateModel(IRepoOrder repoOrder)
        {
            _repoOrder = repoOrder;
        }

        public IActionResult OnGet()
        {
            Order = new Order
            {
                OrderDate = DateTime.Now,
                OrderStatus = 2
            };
            return Page();
        }

        [BindProperty]
        public Order Order { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Order.Id))
            {
                Order.Id = CommonMethods.Id_Guid();
            }
            if (Order.OrderDate == default)
            {
                Order.OrderDate = DateTime.Now;
            }

            await _repoOrder.AddEntityAsync(Order);
            return RedirectToPage("./Index");
        }
    }
}
