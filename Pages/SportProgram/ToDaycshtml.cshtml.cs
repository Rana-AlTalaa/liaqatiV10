using liaqatiV10.Models;
using System.Security.Claims;

namespace liaqatiV10.Pages.ProgramPages
{
    [AllowAnonymous]
    public class ToDaycshtmlModel : PageModel
    {
        readonly IRepoProgram _context;
        readonly IRepoProgramExercies _repocontext;
        readonly IRepoExercise _repocontextExer;
        readonly IRepoTraking _repoTraking;
        readonly IRepoOrder_Details _repoOrder_Details;
        private readonly IHttpContextAccessor _HttpContextAccessor;

        public ToDaycshtmlModel(
            IRepoProgram context,
            IRepoProgramExercies repocontext,
            IRepoExercise repocontextExer,
            IRepoTraking repoTraking,
            IRepoOrder_Details repoOrder_Details,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _repocontext = repocontext;
            _repocontextExer = repocontextExer;
            _repoTraking = repoTraking;
            _repoOrder_Details = repoOrder_Details;
            _HttpContextAccessor = httpContextAccessor;
        }

        [BindProperty(SupportsGet = true)]
        public List<Exercise> Exercises { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public List<Tracking> Tracking { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public List<Exercies_program> Exercies_programs { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public DateTime Today { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ID { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime Start { get; set; }

        [BindProperty(SupportsGet = true)]
        public int day { get; set; }

        [BindProperty(SupportsGet = true)]
        public int week { get; set; }

        public async Task OnGet(string? id, DateTime? DateDay, DateTime? startProgram)
        {
            DateDay ??= DateTime.Today;
            startProgram ??= DateDay;

            Today = DateDay.Value;
            ID = id;
            Start = startProgram.Value;

            int offsetDays = (DateDay.Value.Date - startProgram.Value.Date).Days + 1;
            if (offsetDays < 1) offsetDays = 1;
            week = ((offsetDays - 1) / 7) + 1;
            day = ((offsetDays - 1) % 7) + 1;

            if (string.IsNullOrEmpty(id))
            {
                return;
            }

            Exercies_programs = (await _repocontext.GetAllExercies_program())
                .Where(p => p.SportsProgramId == id && p.Day == day && p.Week == week)
                .ToList();

            var user = _HttpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return;
            }

            var orderdetails = (await _repoOrder_Details.GetAllAsync())
                .FirstOrDefault(p => p.ServiceId == id && p.Order?.UserId == userId);

            if (orderdetails is null)
            {
                return;
            }

            var allTrackings = (await _repoTraking.GetAllAsync()).ToList();

            foreach (Exercies_program ex in Exercies_programs)
            {
                var tr = allTrackings.FirstOrDefault(p =>
                    p.Exercies_programId == ex.Id &&
                    p.Order_Details?.Order?.UserId == userId);

                if (tr == null)
                {
                    Tracking track = new Tracking()
                    {
                        Id = CommonMethods.Id_Guid(),
                        CreatedDate = orderdetails.CreatedDate,
                        Exercies_programId = ex.Id,
                        Iscomplete = false,
                        Order_DetailsId = orderdetails.Id,
                    };

                    Tracking.Add(track);
                    await _repoTraking.AddEntityAsync(track);
                }
                else
                {
                    Tracking.Add(tr);
                }
            }
        }

        public async Task<IActionResult> OnPostUpdateTraking(string id, bool Iscomplete)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Tracking? tracking = await _repoTraking.GetByIDAsync(id);
            if (tracking == null)
            {
                return NotFound();
            }

            tracking.Iscomplete = Iscomplete;
            await _repoTraking.UpdateEntityAsync(tracking);
            return Page();
        }
    }
}
