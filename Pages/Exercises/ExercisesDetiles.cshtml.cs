#nullable disable
namespace liaqatiV10.Pages.Exercises
{
    public class ExercisesDetilesModel : PageModel
    {
        private readonly IRepoExercise _repoExercise;
        readonly LiaqatiDBContext _context;

        public string Message { get; set; }
        public Exercise exercise = new Exercise();

        // تقييمات هذا التمرين فقط
        public List<Rate> exerciseRates { get; set; } = new();
        public bool CanRate { get; set; }

        [BindProperty]
        public int NewRateReview { get; set; }

        public ExercisesDetilesModel(IRepoExercise repoExercise, LiaqatiDBContext context)
        {
            _repoExercise = repoExercise;
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            exercise = await _repoExercise.GetByIDAsync(id);
            if (exercise == null)
            {
                Message = "NotFound";
                return NotFound();
            }

            // تقييمات هذا التمرين فقط
            exerciseRates = await _context.TblRate
                .Where(r => r.ExerciseId == id)
                .OrderByDescending(r => r.review_date)
                .ToListAsync();

            CanRate = User.Identity?.IsAuthenticated == true;
            return Page();
        }

        public async Task<IActionResult> OnPostAddRateAsync(string id)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            if (id != null && NewRateReview >= 1 && NewRateReview <= 5)
            {
                var rate = new Rate
                {
                    Id = Guid.NewGuid().ToString(),
                    type = "تمارين",
                    Review = NewRateReview,
                    review_date = DateTime.Now,
                    ExerciseId = id
                };

                await _context.TblRate.AddAsync(rate);

                // إعادة حساب متوسط التقييم للتمرين (نجوم 1-5 => نسبة 0-100)
                var reviews = await _context.TblRate
                    .Where(r => r.ExerciseId == id)
                    .Select(r => r.Review)
                    .ToListAsync();
                // التقييم الجديد ما زال في السياق وليس في القائمة أعلاه
                var allReviews = reviews.Concat(new[] { rate.Review });
                var ex = await _repoExercise.GetByIDAsync(id);
                if (ex != null)
                {
                    ex.RatePercentage = allReviews.Average() * 20;
                    _context.TblExercises.Update(ex);
                }

                await _context.SaveChangesAsync();

                TempData["RateSuccess"] = true;
            }

            return RedirectToPage(new { id });
        }
    }
}
