using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace liaqatiV10.Pages.Articles
{
    [AllowAnonymous]
    public class ArticleDetailModel : PageModel
    {
        readonly IRepoArticles _repoArticles;
        readonly IRepoExercise _repoExercise;
        readonly IRepoComments _repoComments;
        readonly IRepoFavorite _IRepoFavorite;
        readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public ArticleDetailModel(IRepoArticles repoArticles, IRepoExercise repoExercise, IRepoComments repoComments,
            UserManager<User> userManager, IRepoFavorite iRepoFavorite, SignInManager<User> signInManager)
        {
            _repoArticles = repoArticles;
            _repoExercise = repoExercise;
            _repoComments = repoComments;
            _userManager = userManager;
            _IRepoFavorite = iRepoFavorite;
            _signInManager = signInManager;
        }

        [BindProperty(SupportsGet = true)]
        public Article? item { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<Article> Articles { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<Exercise> Exercises { get; set; }

        // مفضلة المستخدم الحالي (null للزائر غير المسجّل)
        public List<Favorite>? Favorites { get; set; }

        public List<Comments> ArtComments { get; set; } = new();
        public bool CanComment { get; set; }

        [BindProperty]
        public string? NewComment { get; set; }



        public async Task<IActionResult> OnGet(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            item = await _repoArticles.GetByIDAsync(id);
            if (item == null)
                return NotFound();

            Articles = (await _repoArticles.GetTopAsync(5)).Where(a => a.Id != id).Take(4).ToList();
            Exercises = (await _repoExercise.GetAllAsync()).Take(3).ToList();

            if (User.Identity?.IsAuthenticated == true)
            {
                Favorites = await _IRepoFavorite.GetByUserIDAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            }

            // كمنتات هذه المقالة فقط
            ArtComments = (await _repoComments.GetByArticleAsync(id)).ToList();
            CanComment = User.Identity?.IsAuthenticated == true;

            return Page();
        }

        public async Task<IActionResult> OnPostAddCommentAsync(string id)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || string.IsNullOrEmpty(id))
            {
                return Challenge();
            }

            if (string.IsNullOrWhiteSpace(NewComment) || NewComment.Trim().Length < 2)
            {
                TempData["CommentError"] = "اكتب تعليقك (حرفان على الأقل).";
                return RedirectToPage(new { id });
            }

            var comment = new Comments
            {
                Id = Guid.NewGuid().ToString(),
                Date = DateTime.Now,
                Comment = NewComment.Trim(),
                commentFor = "مقالات",
                repliedFor = "",
                articlesId = id
            };

            await _repoComments.AddEntityAsync(comment);

            TempData["CommentSuccess"] = true;
            return RedirectToPage(new { id });
        }
    }
}
