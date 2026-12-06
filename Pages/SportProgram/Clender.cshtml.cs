using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Pages.SportProgram
{
    public class ClenderModel : PageModel
    {
        readonly IRepoProgram _repoProgram;
        readonly IRepoProgramExercies _repocontext;
        readonly IRepoExercise _repocontextExer;

        public ClenderModel(IRepoProgram repoProgram, IRepoProgramExercies repocontext, IRepoExercise repocontextExer)
        {
            _repoProgram = repoProgram;
            _repocontext = repocontext;
            _repocontextExer = repocontextExer;
        }

        [BindProperty(SupportsGet = true)]
        public List<SportsProgram> Sports { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public SportsProgram? SportsProgram { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<Event> Events { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ExerId { get; set; }

        public async Task<IActionResult> OnGet(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Events = new List<Event>();
            DateTime date = DateTime.Now;

            SportsProgram? sport = await _repoProgram.GetProgram(id);
            if (sport == null)
            {
                return NotFound();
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
                        Events.Add(new Event()
                        {
                            Id = id,
                            title = ex?.Title ?? "تمارين اليوم",
                            start = DateOnly.FromDateTime(date).ToString("yyyy-MM-dd")
                        });
                    }

                    date = date.AddDays(1);
                }
            }

            return Page();
        }
    }
}
