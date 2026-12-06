using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class ProgramExerciesController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoProgramExercies _repoProgramExercies;

        public ProgramExerciesController(LiaqatiDBContext context, IRepoProgramExercies repoProgramExercies)
        {
            _context = context;
            _repoProgramExercies = repoProgramExercies;
        }

        [HttpGet("AllProgramExercies")]
        public async Task<ActionResult<List<Exercies_program>>> GetAllProgramExercies()
        {
            return Ok(await _context.TblExercies_program.AsNoTracking().ToListAsync());
        }

        [HttpGet("AllProgramExercies/{id}")]
        public async Task<ActionResult<List<Exercies_program>>> GetAllProgramExerciesByProgramId(string id)
        {
            var list = await _context.TblExercies_program.AsNoTracking().Where(p => p.SportsProgramId == id).ToListAsync();
            return Ok(list);
        }

        [HttpPost("AddProgramExercies")]
        public async Task<ActionResult<Exercies_program>> AddProgramExercies([FromBody] VmProgamExercies VmExercies_program)
        {
            if (VmExercies_program == null)
            {
                return BadRequest();
            }

            Exercies_program Exercies_program = new()
            {
                Id = string.IsNullOrWhiteSpace(VmExercies_program.Id) ? CommonMethods.Id_Guid() : VmExercies_program.Id,
                ExerciseId = VmExercies_program.exerciseId,
                SportsProgramId = VmExercies_program.sportsProgramId,
                Day = VmExercies_program.Day,
                Week = VmExercies_program.Week
            };

            await _context.TblExercies_program.AddAsync(Exercies_program);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر ربط التمرين بالبرنامج الرياضي." });
            }

            return Ok(Exercies_program);
        }

        [HttpGet("CountExersie")]
        [AllowAnonymous]
        public ActionResult<VmExerciesProgramDetails> CountExersie(string id, int week, int day)
        {
            var list = _repoProgramExercies.GetMultiExercies_program(id, week, day);
            var Count = list.Count;
            VmExerciesProgramDetails Exer = new() { list = list, Count = Count };

            return Ok(Exer);
        }
    }
}