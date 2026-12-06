using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.SportProgram
{
    public class ProgramDetailsModel : PageModel
    {

        readonly IRepoProgram _repoProgram;
        readonly LiaqatiDBContext _context;
        readonly IRepoComment_Servies _repoComments;
        readonly UserManager<User> _userManager;

        public ProgramDetailsModel(LiaqatiDBContext context, IRepoProgram repoProgram, IRepoComment_Servies repoComments, UserManager<User> userManager)
        {
            _repoProgram = repoProgram;
            _context = context;
            _repoComments = repoComments;
            _userManager = userManager;
        }
        [BindProperty]
        public SportsProgram? sports { set; get; }

        public int days { get; set; }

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


            reicpes = _context.TblHealthyRecipe.OrderBy(x => x.Id).Take(4).ToList();
            Articles = _context.TblArticles.OrderBy(x => x.Id).Take(4).ToList();
            exercises = _context.TblExercises.OrderBy(x => x.Id).Take(3).ToList();
            // كمنتات وتقييمات هذه الخدمة فقط (بدل البذور العامة)
            comments = (await _repoComments.GetByServiceAsync(id)).ToList();
            CanComment = User.Identity?.IsAuthenticated == true;
            days = sports.Length * 7;

            return Page();



        }

        public async Task<IActionResult> OnPostAddCommentAsync(string id)
        {
            var result = await _repoComments.AddUserCommentAsync(User, _userManager, id, NewComment, NewCommentStars, "برنامج رياضي");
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
