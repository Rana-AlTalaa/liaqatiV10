using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.SportProgram
{
    public class ProgramDetailsModel : PageModel
    {

        readonly IRepoProgram _repoProgram;
        readonly IRepoProgramExercies _repocontext;
        readonly IRepoArticles _repoArticles;
        readonly IRepoExercise _repocontextExer;
        readonly LiaqatiDBContext _context;
        readonly IRepoComment_Servies _repoComments;
        readonly UserManager<User> _userManager;

        public ProgramDetailsModel(LiaqatiDBContext context, IRepoArticles repoArticel, IRepoProgram repoProgram, IRepoProgramExercies repocontext, IRepoExercise repocontextExer, IRepoComment_Servies repoComments, UserManager<User> userManager)
        {
            _repoProgram = repoProgram;
            _repocontext = repocontext;
            _repocontextExer = repocontextExer;
            _context = context;
            _repoArticles = repoArticel;
            _repoComments = repoComments;
            _userManager = userManager;
        }
        [BindProperty]
        public SportsProgram? sports { set; get; }

        public int days { get; set; }

        public List<Exercies_program> exercies_Programs { get; set; }

        public List<Article> Articles { get; set; }
        public List<HealthyRecipe> reicpes { get; set; }
        public List<Comment_Servies> comments { get; set; } = new();
        public bool CanComment { get; set; }
        public List<Exercise> exercises { get; set; } = new();

        [BindProperty]
        public string? NewComment { get; set; }

        [BindProperty]
        public int NewCommentStars { get; set; }



        public async Task<IActionResult> OnGetAsync(string id)

        {

            try
            {
                sports = await _repoProgram.GetProgram(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (sports == null)
            {
                return Redirect("/SportProgram");
            }

            try
            {
                foreach (var item in sports.Exercies_Programs!)
                {
                    item.SportsProgram = null;

                }
                foreach (var item in sports.Exercies_Programs!)
                {
                    item.Exercise = null;

                }

                //sports.Services.Category = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            if (sports.Services != null)
            {
                sports.Services.SportsProgram = null;
            }


            reicpes = _context.TblHealthyRecipe.Take(4).OrderBy(x => x).ToList();
            Articles = _context.TblArticles.Take(4).OrderBy(x => x).ToList();
            exercises = _context.TblExercises.Take(3).OrderBy(x => x).ToList();
            // كمنتات وتقييمات هذه الخدمة فقط (بدل البذور العامة)
            comments = (await _repoComments.GetByServiceAsync(id)).ToList();
            CanComment = User.Identity?.IsAuthenticated == true;
            days = sports.Length * 7;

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

            if (string.IsNullOrWhiteSpace(NewComment) || NewCommentStars < 1 || NewCommentStars > 5)
            {
                TempData["CommentError"] = "اكتب تعليقك واختر تقييمًا من نجمة إلى خمس نجوم.";
                return RedirectToPage(new { id });
            }

            var comment = new Comment_Servies
            {
                Id = Guid.NewGuid().ToString(),
                Date = DateTime.Now,
                Comment = NewComment.Trim(),
                commentFor = "برنامج رياضي",
                repliedFor = "",
                Image = user.Photo ?? "",
                Name = string.Join(" ", new[] { user.Fname, user.Lname }.Where(s => !string.IsNullOrEmpty(s))),
                RatePercentage = NewCommentStars * 20,
                ServicesId = id
            };

            await _repoComments.AddCommentAndRecalcRateAsync(comment);

            TempData["CommentSuccess"] = true;
            return RedirectToPage(new { id });
        }
    }
}
