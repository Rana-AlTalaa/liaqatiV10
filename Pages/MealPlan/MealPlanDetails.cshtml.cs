namespace liaqatiV10.Pages.MealPlan
{
    public class MealPlanDetailsModel : PageModel
    {

        readonly IRepoMealPlans _repoMealPlan;
        readonly LiaqatiDBContext _context;
        readonly IRepoComment_Servies _repoComments;
        readonly UserManager<User> _userManager;

        public MealPlanDetailsModel(LiaqatiDBContext context, IRepoMealPlans repoMealPlan, IRepoComment_Servies repoComments, UserManager<User> userManager)
        {
            _repoMealPlan = repoMealPlan;
            _context = context;
            _repoComments = repoComments;
            _userManager = userManager;
        }


        [BindProperty]
        public MealPlans? mealplans { set; get; }

        public int days { get; set; }

        public List<Article> Articles { get; set; }
        public List<Comment_Servies> comments { get; set; } = new();
        public bool CanComment { get; set; }
        public List<Exercise> exercises { get; set; } = new();

        [BindProperty]
        public string? NewComment { get; set; }

        [BindProperty]
        public int NewCommentStars { get; set; }
        public async Task<IActionResult> OnGet(string id)
        {


            try
            {
                mealplans = await _repoMealPlan.GetByIDAsync(id);


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Articles = _context.TblArticles.Take(4).OrderBy(x => x.Id).ToList();
            exercises = _context.TblExercises.Take(3).OrderBy(x => x.Id).ToList();
            // كمنتات وتقييمات هذه الخدمة فقط (بدل البذور العامة)
            comments = (await _repoComments.GetByServiceAsync(id)).ToList();
            CanComment = User.Identity?.IsAuthenticated == true;
            if (mealplans == null)
            {
                return Redirect("/MealPlan");
            }
            days = (mealplans.Length ?? 0) * 7;
            ////ala


            return Page();
        }

        public async Task<IActionResult> OnPostAddCommentAsync(string id)
        {
            var result = await _repoComments.AddUserCommentAsync(User, _userManager, id, NewComment, NewCommentStars, "أنظمة غذائية");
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
