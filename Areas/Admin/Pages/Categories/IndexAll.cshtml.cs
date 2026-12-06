namespace liaqatiV10.Areas.Admin.Pages.Categories
{
    public class IndexAllModel : PageModel
    {
        public enum ShowModelCat { None, Edit, Add }

        private readonly IRepoCategory _repoCategory;

        public IndexAllModel(IRepoCategory repoCategory)
        {
            _repoCategory = repoCategory;
        }

        [BindProperty(SupportsGet = true)]
        public Category Category { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public CategoriesQueryParamters categoriesQueryParamters { get; set; } = new();

        public QueryPageResult<Category> QueryPageResult { get; set; } = new();

        public IEnumerable<SelectListItem> lstPageSize { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem(){Value="5", Text="5"},
            new SelectListItem(){Value="10", Text="10"},
            new SelectListItem(){Value="20", Text="20"}
        };

        public IEnumerable<SelectListItem> SortList { get; set; } = new List<SelectListItem>
        {
            new SelectListItem(){Value=nameof(Models.Category.Name), Text="اسم الصنف"},
            new SelectListItem(){Value=nameof(Models.Category.Target), Text="تابع إلى"}
        };

        public IList<Category> LstCategory { get; set; } = new List<Category>();
        public List<SelectListItem> LstTargets { get; set; } = new();
        public ShowModelCat showModel { get; set; } = ShowModelCat.None;

        private async Task LoadTargetsAndResultsAsync()
        {
            LstTargets = Database.GetListOfTargets().Values
                .Select(item => new SelectListItem { Value = item, Text = item })
                .ToList();

            LstCategory = (await _repoCategory.GetAllAsync()).ToList();
            QueryPageResult = await _repoCategory.SearchCategory(categoriesQueryParamters);
        }

        public async Task OnGetAsync()
        {
            await LoadTargetsAndResultsAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string? Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                return NotFound();
            }

            var category = await _repoCategory.GetByIDAsync(Id);
            if (category != null)
            {
                await _repoCategory.DeleteEntityAsync(category);
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (Category.Target == "-1")
            {
                ModelState.AddModelError("Category.Target", "يرجى اختيار اسم الجدول");
            }

            if (!ModelState.IsValid)
            {
                await LoadTargetsAndResultsAsync();
                showModel = ShowModelCat.Add;
                return Page();
            }

            Category.Id = CommonMethods.Id_Guid();
            await _repoCategory.AddEntityAsync(Category);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            if (Category.Target == "-1")
            {
                ModelState.AddModelError("Category.Target", "يرجى اختيار اسم الجدول");
            }

            if (!ModelState.IsValid)
            {
                await LoadTargetsAndResultsAsync();
                showModel = ShowModelCat.Edit;
                return Page();
            }

            var category = await _repoCategory.GetByIDAsync(Category.Id);
            if (category != null)
            {
                category.Name = Category.Name;
                category.Description = Category.Description;
                category.Target = Category.Target;
                await _repoCategory.UpdateEntityAsync(category);
            }
            return RedirectToPage();
        }
    }
}