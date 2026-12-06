#nullable disable
using liaqatiV10.Services.CustomValidation;
using liaqatiV10.Services.CustomValidationAttribute;

namespace liaqatiV10.Pages.Products
{
    public class EditProductModel : PageModel
    {

        private readonly IRepoProducts _repoProducts;
        private readonly IRepoCategory _repoCategory;
        private readonly IFormFileMang _IFormFileMang;
        private readonly IRepoFiles _RepoFiles;
        public EditProductModel(IFormFileMang iFormFileMang, IRepoFiles repoFiles, IRepoProducts repoProducts, IRepoCategory repoCategory)
        {
            _IFormFileMang = iFormFileMang;
            _RepoFiles = repoFiles;
            _repoProducts = repoProducts;
            _repoCategory = repoCategory;
        }
        public SelectList CatogeryName { get; set; }


        [BindProperty(SupportsGet = true)]
        public Product Product { get; set; }
        [AllowedExtensionsMulti(new string[] { ".png", ".jpg" }, ErrorMessage = " نوع الملف يجب أن يكون jpg , png  ")]
        [FilesMaxSizeMulti(maxFileSize: 1024 * 1024 * 2, "حجم الملف يزيد عن 2 ميغا بايت")]
        [BindProperty, Display(Name = "أصف صور المنتج")]
        public IFormFileCollection Images { get; set; }
        public List<string> paths { get; set; }
        private async Task<SelectList> LoadCategoriesAsync()
        {
            var arabicTarget = Database.GetListOfTargets()[nameof(Models.Product)];
            return new SelectList(
                (await _repoCategory.GetAllAsync()).Where(c => c.Target != null && (c.Target.Contains(nameof(Models.Product)) || c.Target == arabicTarget)),
                nameof(Category.Id), nameof(Category.Name));
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            CatogeryName = await LoadCategoriesAsync();

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var product = await _repoProducts.GetByIDAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            if (!AdminAccess.CanManage(User, product.Services?.UserId))
            {
                return Forbid();
            }

            paths = (await _RepoFiles.GetAllAsync()).Where(file => file.ServiceId == product.Id).Select(fil => fil.Path).ToList();
            Product = product;

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            CatogeryName = await LoadCategoriesAsync();

            if (string.IsNullOrEmpty(Product?.Id))
            {
                return NotFound();
            }

            var id = Product.Id;
            var item = await _repoProducts.GetByIDAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            if (!AdminAccess.CanManage(User, item.Services?.UserId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                paths = (await _RepoFiles.GetAllAsync()).Where(file => file.ServiceId == id).Select(fil => fil.Path).ToList();
                return Page();
            }

            if (item.Services != null && Product.Services != null)
            {
                item.Services.Title = Product.Services.Title;
                item.Services.Price = Product.Services.Price;
                item.Services.Description = Product.Services.Description;
                if (!string.IsNullOrEmpty(Product.Services.CategoryId) && Product.Services.CategoryId != "-1")
                {
                    item.Services.CategoryId = Product.Services.CategoryId;
                }
            }
            item.Discount = Product.Discount;
            if (Images?.Count > 0)
            {
                List<Files> ImagesPaths = new();
                foreach (var formFile in Images)
                {
                    ImagesPaths.Add(new Files() { Id = CommonMethods.Id_Guid(), ServiceId = id, Path = await _IFormFileMang.Upload(formFile, "images", "products") });
                }
                List<Files> images = (await _RepoFiles.GetAllAsync()).Where(file => file.ServiceId == id).ToList();
                foreach (var image in images)
                {
                    await _RepoFiles.DeleteEntityAsync(image);
                    _IFormFileMang.DeleteFile(image.Path);
                }
                await _RepoFiles.AddRangeOfFiles(ImagesPaths);
                await _RepoFiles.SaveAsync();
                if (ImagesPaths.Count > 0)
                {
                    item.ImgUrl = ImagesPaths[0].Path;
                }
            }

            await _repoProducts.UpdateEntityAsync(item);

            return RedirectToPage("./Index");
        }
    }
}