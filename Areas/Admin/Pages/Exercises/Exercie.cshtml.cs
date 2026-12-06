namespace liaqatiV10.Areas.Admin.Pages.Exercises
{
    public class ExercieModel : PageModel
    {
        private readonly IRepoExercise _repoExercise;

        public ExercieModel(IRepoExercise repoExercise)
        {
            _repoExercise = repoExercise;
        }

        public IList<Exercise> Exercises { get; set; } = new List<Exercise>();

        public async Task OnGetAsync()
        {
            if (_repoExercise != null)
            {
                Exercises = (await _repoExercise.GetAllAsync()).ToList();
            }
        }
    }
}
