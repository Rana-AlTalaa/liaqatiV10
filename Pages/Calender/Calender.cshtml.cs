using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Pages.Calender
{
    [AllowAnonymous]
    public class CalenderModel : PageModel
    {
        readonly IRepoProgram _context;
        readonly IRepoProgramExercies _repocontext;
        readonly IRepoExercise _repocontextExer;

        public CalenderModel(IRepoProgram context, IRepoProgramExercies repocontext, IRepoExercise repocontextExer)
        {
            _context = context;
            _repocontext = repocontext;
            _repocontextExer = repocontextExer;
        }

        [BindProperty(SupportsGet = true)]
        public List<SportsProgram> Sports { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public SportsProgram? SportsProgram { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<Event> events { get; set; } = new();

        public async Task OnGet(string? id = null)
        {
            events = new List<Event>();
            DateTime date = DateTime.Now;

            var targetId = string.IsNullOrEmpty(id) ? "7ff237a7-96df-4bed-b5d9-78ad69ae6ba3" : id;
            SportsProgram? sport = await _context.GetProgram(targetId);
            if (sport is null && string.IsNullOrEmpty(id))
            {
                sport = (await _context.GetAllProgram()).FirstOrDefault();
            }

            if (sport is null)
            {
                return;
            }

            SportsProgram = sport;
            var weeks = sport.Length;

            for (int b = 1; b <= weeks; b++)
            {
                for (int bb = 1; bb <= 7; bb++)
                {
                    List<Exercies_program> exercies_Programs = _repocontext.GetMultiExercies_program(sport.Id, b, bb);
                    foreach (Exercies_program exercies in exercies_Programs)
                    {
                        Exercise? ex = exercies.Exercise ?? (exercies.ExerciseId != null ? await _repocontextExer.GetByIDAsync(exercies.ExerciseId) : null);
                        if (ex is not null)
                        {
                            events.Add(new Event()
                            {
                                Id = ex.Id,
                                title = ex?.Title ?? "",
                                start = DateOnly.FromDateTime(date).ToString("yyyy-MM-dd")
                            });
                        }
                    }
                    date = date.AddDays(1);
                }
            }
        }
    }
}
