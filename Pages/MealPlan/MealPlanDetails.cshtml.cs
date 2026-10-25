namespace liaqatiV10.Pages.MealPlan
{
    public class MealPlanDetailsModel : PageModel
    {

        readonly IRepoMealPlans _repoMealPlan;
        readonly IRepoArticles _repoArticles;
        readonly IRepoExercise _repocontextExer;
        readonly LiaqatiDBContext _context;
        readonly IRepoComment_Servies _repoComments;
        readonly UserManager<User> _userManager;

        public MealPlanDetailsModel(LiaqatiDBContext context, IRepoArticles repoArticel, IRepoMealPlans repoMealPlan, IRepoExercise repocExer, IRepoComment_Servies repoComments, UserManager<User> userManager)
        {
            _repoArticles = repoArticel;
            _repocontextExer = repocExer;
            _repoMealPlan = repoMealPlan;
            _context = context;
            _repoComments = repoComments;
            _userManager = userManager;
        }


        [BindProperty]
        public MealPlans? mealplans { set; get; }

        public int days { get; set; }

        public List<Meal_Healthy> Meal_Healthy { get; set; }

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
            days = (int)(mealplans.Length * 7);
            ////ala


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
                commentFor = "أنظمة غذائية",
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
