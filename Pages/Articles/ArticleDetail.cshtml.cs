using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.Articles
{
    public class ArticleDetailModel : PageModel
    {
        readonly IRepoArticles _repoArticles;
        readonly IRepoExercise _repoExercise;
        readonly IRepoComments _repoComments;
        readonly UserManager<User> _userManager;

        public ArticleDetailModel(IRepoArticles repoArticles, IRepoExercise repoExercise, IRepoComments repoComments, UserManager<User> userManager)
        {
            _repoArticles = repoArticles;
            _repoExercise = repoExercise;
            _repoComments = repoComments;
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public Article item { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<Article> Articles { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<Exercise> Exercises { get; set; }

        public List<Comments> ArtComments { get; set; } = new();
        public bool CanComment { get; set; }

        [BindProperty]
        public string? NewComment { get; set; }



        public async Task<IActionResult> OnGet(string id)
        {

            Articles = ((await _repoArticles.GetAllAsync()).Skip(0).Take(5)).ToList();
            Exercises = ((await _repoExercise.GetAllAsync()).Skip(0).Take(3)).ToList();



            if (id is null)
                return NotFound();

             item = await _repoArticles.GetByIDAsync(id);

            if(item == null)
                return NotFound();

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
