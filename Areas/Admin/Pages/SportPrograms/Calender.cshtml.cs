namespace liaqatiV10.Areas.Admin.Pages.Programs
{
    public class CalenderModel : PageModel
    {
        private readonly IRepoProgram _repoProgram;
        private readonly IRepoExercise _repoExercise;

        public CalenderModel(IRepoProgram repoProgram, IRepoExercise repoExercise)
        {
            _repoProgram = repoProgram;
            _repoExercise = repoExercise;
        }

        [BindProperty(SupportsGet = true)]
        public string id { get; set; } = "";

        public List<object> data { get; set; } = new List<object>();

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var program = await _repoProgram.GetProgram(id);
            if (program == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, program.Services?.UserId))
            {
                return Forbid();
            }

            if (program.Exercies_Programs != null)
            {
                foreach (var item in program.Exercies_Programs)
                {
                    Exercise? exercise = !string.IsNullOrEmpty(item.ExerciseId)
                        ? await _repoExercise.GetByIDAsync(item.ExerciseId)
                        : null;
                    data.Add(new { Id = CommonMethods.Id_Guid(), name = exercise?.Title });
                }
            }

            return Page();
        }
    }
}