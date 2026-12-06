namespace liaqatiV10.Pages.ProgramPages
{
    [AllowAnonymous]

    public class DetailsModel : PageModel
    {
        readonly IRepoExercise _repocontextExer;
        readonly LiaqatiDBContext _context;
        public DetailsModel(IRepoExercise repocontextExer, LiaqatiDBContext context)
        {
            _repocontextExer = repocontextExer;
            _context = context;
        }


        [BindProperty(SupportsGet = true)]
        public Exercise Exercise { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<Exercise> ExerciseList { get; set; } = new();


        public async Task<IActionResult> OnGet(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Exercise? exercise = await _repocontextExer.GetByIDAsync(id);

            if (exercise == null)
            {
                return NotFound();
            }

            Exercise = exercise;
            ExerciseList = _context.TblExercises.OrderBy(e => e.Id).Take(3).ToList();

            return Page();
        }




    }
}
