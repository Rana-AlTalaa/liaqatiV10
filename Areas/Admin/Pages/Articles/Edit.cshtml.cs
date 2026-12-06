using liaqatiV10.Services.CustomValidation;
using liaqatiV10.Services.CustomValidationAttribute;

namespace liaqatiV10.Areas.Admin.Pages.Articles
{
    public class EditModel : PageModel
    {
        private readonly IRepoArticles _repoArticles;
        private readonly IRepoCategory _repoCategory;
        private readonly IFormFileMang _formFileMang;

        public EditModel(IRepoArticles repoArticles, IRepoCategory repoCategory, IFormFileMang formFileMang)
        {
            _repoArticles = repoArticles;
            _repoCategory = repoCategory;
            _formFileMang = formFileMang;
        }
        [BindProperty]
        [Display(Name = "أضف صورة")]
        [AllowedExtensions(new string[] { ".png", ".jpg" }, ErrorMessage = " نوع الملف يجب أن يكون jpg , png  ")]
        [FilesMaxSize(maxFileSize: 1024 * 1024 * 2, "حجم الملف يزيد عن 2 ميغا بايت")]
        public IFormFile? Image { get; set; }

        [BindProperty]
        public Article Articles { get; set; } = default!;
        public SelectList CategoriesSelect { get; set; }


        private async Task<SelectList> LoadCategoriesAsync()
        {
            var arabicTarget = Database.GetListOfTargets()[nameof(Article)];
            return new SelectList(
                (await _repoCategory.GetAllAsync()).Where(c => c.Target == arabicTarget || c.Target == nameof(Article)),
                nameof(Category.Id), nameof(Category.Name));
        }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            CategoriesSelect = await LoadCategoriesAsync();

            if (id == null || _repoArticles == null)
            {
                return NotFound();
            }

            var articles = await _repoArticles.GetByIDAsync(id);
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

        public async Task<IActionResult> OnPostAsync()
        {
            CategoriesSelect = await LoadCategoriesAsync();
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (Articles is null || string.IsNullOrEmpty(Articles.Id))
            {
                return NotFound();
            }

            var articles = await _repoArticles.GetByIDAsync(Articles.Id);
            if (articles is null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, articles.UserId))
            {
                return Forbid();
            }

            articles.Introduction = Articles.Introduction;
            articles.Description = Articles.Description;
            articles.Title = Articles.Title;
            articles.CategoryId = Articles.CategoryId;
            articles.avgReading = Articles.avgReading;

            if (Image != null)
            {
                articles.Image = await _formFileMang.Upload(Image, "Images", "Articles");
            }

            await _repoArticles.UpdateEntityAsync(articles);
            return RedirectToPage("./Index");
        }


    }
}
