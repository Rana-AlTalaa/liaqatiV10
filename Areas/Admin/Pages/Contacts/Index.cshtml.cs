namespace liaqatiV10.Areas.Admin.Contacts
{
    public class IndexModel : PageModel
    {
        private readonly IRepoContactUs _IRepoContactUs;

        public IndexModel(IRepoContactUs IRepoContactUs)
        {
            _IRepoContactUs = IRepoContactUs;
        }

        public IQueryable<ContactUs> ContactUses { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public QueryParameters qParamters { get; set; } = new();

        public QueryPageResult<Models.ContactUs> QueryPageResult { get; set; } = new();

        public IEnumerable<SelectListItem> lstPageSize { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem() { Value = "5", Text = "5" },
            new SelectListItem() { Value = "10", Text = "10" },
            new SelectListItem() { Value = "20", Text = "20" }
        };

        public IEnumerable<SelectListItem> SortList { get; set; } = new List<SelectListItem>
        {
            new SelectListItem() { Value = nameof(ContactUs.FullName), Text = "الاسم" },
            new SelectListItem() { Value = nameof(ContactUs.Phone), Text = "رقم الجوال" },
            new SelectListItem() { Value = nameof(ContactUs.Email), Text = "الإيميل" },
            new SelectListItem() { Value = nameof(ContactUs.CreatedDate), Text = "تاريخ الإرسال" },
        };

        public async Task OnGetAsync()
        {
            if (_IRepoContactUs == null) return;

            ContactUses = (await _IRepoContactUs.GetAllAsync()).AsQueryable();
            bool isAsc = string.Equals(qParamters.SortOrder, "asc", StringComparison.OrdinalIgnoreCase);
            bool isDesc = string.Equals(qParamters.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(qParamters.SortBy))
            {
                if (qParamters.SortBy.Equals(nameof(ContactUs.FullName), StringComparison.OrdinalIgnoreCase))
                {
                    ContactUses = isDesc ? ContactUses.OrderByDescending(p => p.FullName) : ContactUses.OrderBy(p => p.FullName);
                }
                else if (qParamters.SortBy.Equals(nameof(ContactUs.Phone), StringComparison.OrdinalIgnoreCase))
                {
                    ContactUses = isDesc ? ContactUses.OrderByDescending(p => p.Phone) : ContactUses.OrderBy(p => p.Phone);
                }
                else if (qParamters.SortBy.Equals(nameof(ContactUs.Email), StringComparison.OrdinalIgnoreCase))
                {
                    ContactUses = isDesc ? ContactUses.OrderByDescending(p => p.Email) : ContactUses.OrderBy(p => p.Email);
                }
                else if (qParamters.SortBy.Equals(nameof(ContactUs.CreatedDate), StringComparison.OrdinalIgnoreCase))
                {
                    ContactUses = isAsc ? ContactUses.OrderBy(p => p.CreatedDate) : ContactUses.OrderByDescending(p => p.CreatedDate);
                }
            }
            else
            {
                ContactUses = ContactUses.OrderByDescending(p => p.CreatedDate);
            }

            QueryPageResult = CommonMethods.GetPageResult(ContactUses, qParamters);
        }

        public async Task<IActionResult> OnPostDeleteAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _IRepoContactUs == null)
            {
                return NotFound();
            }

            var contact = await _IRepoContactUs.GetByIDAsync(id);
            if (contact != null)
            {
                await _IRepoContactUs.DeleteEntityAsync(contact);
            }

            return RedirectToPage("./Index");
        }
    }
}
