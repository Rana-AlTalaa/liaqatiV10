using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class ExerciseApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoExercise _repoExercise;
        private readonly IRepoFavorite _IRepoFavorite;

        public ExerciseApiController(LiaqatiDBContext context, IRepoExercise repoExercise, IRepoFavorite iRepoFavorite)
        {
            _context = context;
            _repoExercise = repoExercise;
            _IRepoFavorite = iRepoFavorite;
        }

        [HttpGet("AllExercise")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Exercise>>> GetAllExercise()
        {
            return Ok(await _context.TblExercises.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetExerciseById/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Exercise>> GetExerciseById(string id)
        {
            var ex = await _context.TblExercises.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (ex == null) return NotFound();
            return Ok(ex);
        }

        [HttpGet("LatesExercise")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Exercise>>> LatesExercise()
        {
            return Ok(await _context.TblExercises.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync());
        }

        [HttpPost("AddExercise")]
        public async Task<ActionResult<Exercise>> AddExercise([FromForm] Exercise Exercise)
        {
            Exercise.Id = string.IsNullOrWhiteSpace(Exercise.Id) ? CommonMethods.Id_Guid() : Exercise.Id;
            await _context.TblExercises.AddAsync(Exercise);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ التمرين." });
            }

            return Ok(Exercise);
        }

        [HttpDelete("DeleteExercise/{id}")]
        public async Task<ActionResult<Exercise>> DeleteExercise(string id)
        {
            Exercise? item = await _context.TblExercises.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, item.UserId))
            {
                return Forbid();
            }

            try
            {
                _context.TblExercises.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف التمرين." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Exercise>>> DeleteMultiExercise([FromForm] string[] ids)
        {
            var plist = new List<Exercise>();
            foreach (string id in ids)
            {
                var exercise = await _context.TblExercises.FindAsync(id);
                if (exercise == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, exercise.UserId))
                {
                    return Forbid();
                }
                plist.Add(exercise);
            }

            try
            {
                _context.TblExercises.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف التمارين المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditExercise/{id}")]
        public async Task<ActionResult<Exercise>> EditExercise(string id, Exercise Exercise)
        {
            var existing = await _context.TblExercises.AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new { e.Id, e.UserId })
                .FirstOrDefaultAsync();
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.UserId))
            {
                return Forbid();
            }

            Exercise.Id = id;
            _context.Entry(Exercise).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل التمرين." });
            }

            return Ok(Exercise);
        }

        [HttpPost]
        [Route("searchforExercise")]
        [AllowAnonymous]
        public async Task<ActionResult> Search([FromBody] ExerciseQueryParamters exqParameters)
        {
            return Ok(await _repoExercise.SearchExercies(exqParameters));
        }

        [HttpGet("AddFavoritesExercises/{id}")]
        [Authorize]
        public async Task<ActionResult<string>> AddFavorites(string id)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid) || string.IsNullOrWhiteSpace(id))
            {
                return Unauthorized();
            }

            string state = await _IRepoFavorite.ToggleUserFavoriteAsync(
                userid,
                id,
                "تمارين",
                f => f.ExerciseId == id,
                f => f.ExerciseId = id);

            return Ok(state);
        }
    }
}