using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Programs
{
    public class EditAddModel : PageModel
    {
        private readonly LiaqatiDBContext _context;

        private readonly IRepoExercise _IRepoExercise;
        private readonly IRepoProgram _IRepoProgram;

        public EditAddModel(LiaqatiDBContext context, IRepoExercise IRepoExercise, IRepoProgram iRepoProgram)
        {
            _context = context;
            _IRepoExercise = IRepoExercise;
            _IRepoProgram = iRepoProgram;
        }

        [BindProperty(SupportsGet = true)]
        public SportsProgram SportsPrograms { get; set; }

        [BindProperty(SupportsGet = true)]
        public Exercies_program Exercies_program { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<string> list { get; set; }

        public IActionResult OnGet(string? id)
        {
            return RedirectToPage("./Index");
        }

        public async Task<IActionResult> OnPostAddSystemAsync()
        {
            if (string.IsNullOrWhiteSpace(SportsPrograms?.Id))
            {
                return NotFound();
            }

            SportsProgram? old = await _IRepoProgram.GetProgram(SportsPrograms.Id);
            if (old is null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, old.Services?.UserId))
            {
                return Forbid();
            }

            old.Exercies_Programs ??= new List<Exercies_program>();
            if (list != null && list.Count > 0)
            {
                var allExercises = (await _IRepoExercise.GetAllAsync()).ToList();
                foreach (var title in list)
                {
                    var matched = allExercises.FirstOrDefault(p => p.Title == title);
                    if (matched == null) continue;

                    old.Exercies_Programs.Add(new Exercies_program()
                    {
                        Id = CommonMethods.Id_Guid(),
                        SportsProgramId = SportsPrograms.Id,
                        Day = Exercies_program?.Day ?? 1,
                        Week = Exercies_program?.Week ?? 1,
                        ExerciseId = matched.Id
                    });
                }
            }

            if (old.Services != null && SportsPrograms.Services != null)
            {
                old.Services.Title = SportsPrograms.Services.Title;
                old.Services.Price = SportsPrograms.Services.Price;
                old.Services.Description = SportsPrograms.Services.Description;
            }
            old.Length = SportsPrograms.Length;
            old.BodyFocus = SportsPrograms.BodyFocus;
            old.Difficulty = SportsPrograms.Difficulty;
            old.Equipment = SportsPrograms.Equipment;
            old.TrainingType = SportsPrograms.TrainingType;
            await _IRepoProgram.UpdateProgram(old);
            return RedirectToPage("./Edit", new { id = old.Id });
        }
    }
}
