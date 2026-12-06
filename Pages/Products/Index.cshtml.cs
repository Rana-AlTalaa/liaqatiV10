#nullable disable

namespace liaqatiV10.Pages.Products
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        private readonly IRepoCategory _IRepoCategory;

        public IndexModel(IRepoCategory iRepoCategory)
        {
            _IRepoCategory = iRepoCategory;
        }

        public IEnumerable<SelectListItem> SortList { get; set; } = new List<SelectListItem> {
            new SelectListItem(){Value="MinPrice",Text="الأقل سعرا"},
            new SelectListItem(){Value="MaxPrice",Text="الأعلى سعرا"},
            new SelectListItem(){Value="MaxRatePercentage",Text="الأغلى تقييما"},
            new SelectListItem(){Value="MinRatePercentage",Text="الأقل تقييما"},
        };

        public IEnumerable<SelectListItem> Categories { get; set; }

        public async Task OnGetAsync()
        {
            // في قاعدة البيانات Target مخزّن باسم النوع الإنجليزي ("Product")، والقاموس يرجّع العربية ("المنتجات")
            Categories = (await _IRepoCategory.GetAllAsync())
                .Where(c => c.Name != null && c.Target != null && c.Target.Contains(nameof(Product)))
                .Select(p => new SelectListItem() { Text = p.Name, Value = p.Id }).Distinct();
        }
    }
}
