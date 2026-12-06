namespace liaqatiV10.Areas.Admin.Pages.Exercises
{
    public class ExerciesDetailsModel : PageModel
    {
        private readonly IRepoExercise _repoExercise;

        public ExerciesDetailsModel(IRepoExercise repoExercise)
        {
            _repoExercise = repoExercise;
        }

        [BindProperty(SupportsGet = true)]
        public Exercise Exercise { set; get; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var exercise = await _repoExercise.GetByIDAsync(id);
            if (exercise == null)
            {
                return NotFound();
            }

            if (!AdminAccess.CanManage(User, exercise.UserId))
            {
                return Forbid();
            }

            Exercise = exercise;
            return Page();
        }
    }
}