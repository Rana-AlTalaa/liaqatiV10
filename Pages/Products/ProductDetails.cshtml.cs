#nullable disable
using System.Security.Claims;

namespace liaqatiV10.Pages.Products
{
    public class ProductDetailsModel : PageModel
    {
        private readonly IRepoProducts _repoProducts;
        private readonly IRepoFavorite _IRepoFavorite;
        private readonly SignInManager<User> _signInManager;
        private readonly IRepoComment_Servies _repoComments;
        private readonly UserManager<User> _userManager;

        public ProductDetailsModel(IRepoProducts repoProducts, IRepoFavorite iRepoFavorite, SignInManager<User> signInManager, IRepoComment_Servies repoComments, UserManager<User> userManager)
        {
            _repoProducts = repoProducts;
            _IRepoFavorite = iRepoFavorite;
            _signInManager = signInManager;
            _repoComments = repoComments;
            _userManager = userManager;
        }
        public ProductVM products { get; set; }
        public List<Comment_Servies> comments { get; set; } = new();
        public bool CanComment { get; set; }

        [BindProperty]
        public string NewComment { get; set; }

        [BindProperty]
        public int NewCommentStars { get; set; }
        public async Task<IActionResult> OnGet(string id)
        {
            products = new();
            if (id is null)
            {
                return NotFound();
            }
            var product = (await _repoProducts.GetByIDAsync(id));
            if (product is null)
            {
                return NotFound();
            }
            if (_signInManager.IsSignedIn(User))
            {
                List<Favorite> favorites = await _IRepoFavorite.GetByUserIDAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
                if (favorites is not null && favorites.Count > 0)
                {
                    Favorite favorite = favorites.Where(p => p.ServicesId != null && p.ServicesId == id).FirstOrDefault();
                    if (favorite is null)
                    {
                        products.IsFavorite = 1;
                    }
                    else
                    {
                        products.IsFavorite = 2;
                    }
                }
                else
                {
                    products.IsFavorite = 1;
                }
            }
            else if (!_signInManager.IsSignedIn(User))
            {
                products.IsFavorite = 0;
            }
            products.Id = product.Id;
            products.Discount = product.Discount;
            products.Title = product.Services?.Title;
            products.CategoryId = product.Services?.CategoryId;
            products.CategoryName = product.Services?.Category?.Name;
            products.Description = product.Services?.Description;
            products.Images = product.Services?.Files?.Select(file => file.Path).ToList();
            products.Price = product.Services?.Price;
            products.PercentageRate = product.Services?.RatePercentage;

            // كمنتات وتقييمات هذه الخدمة فقط
            comments = (await _repoComments.GetByServiceAsync(id)).ToList();
            CanComment = _signInManager.IsSignedIn(User);

            return Page();
        }

        public async Task<IActionResult> OnPostAddCommentAsync(string id)
        {
            var result = await _repoComments.AddUserCommentAsync(User, _userManager, id, NewComment, NewCommentStars, "منتجات");
            if (result.Unauthenticated)
            {
                return Challenge();
            }
            if (!result.Succeeded)
            {
                TempData["CommentError"] = result.ErrorMessage;
                return RedirectToPage(new { id });
            }

            TempData["CommentSuccess"] = true;
            return RedirectToPage(new { id });
        }
    }
}
