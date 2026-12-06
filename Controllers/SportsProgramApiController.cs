using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class SportsProgramApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoProgram _repoprogram;
        private readonly IRepoFavorite _IRepoFavorite;
        private readonly IRepoTraking _repoTraking;

        public SportsProgramApiController(
            LiaqatiDBContext context,
            IRepoProgram repoprogram,
            IRepoFavorite IRepoFavorite,
            IRepoTraking repoTraking)
        {
            _context = context;
            _repoprogram = repoprogram;
            _IRepoFavorite = IRepoFavorite;
            _repoTraking = repoTraking;
        }

        [HttpGet("AllSportsProgram")]
        [AllowAnonymous]
        public async Task<ActionResult<List<SportsProgram>>> GetAllSportsProgram()
        {
            return Ok(await _context.TblSportsProgram.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetSportsProgramById/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<SportsProgram>> GetSportsProgramById(string id)
        {
            var program = await _context.TblSportsProgram.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (program == null) return NotFound();
            return Ok(program);
        }

        [HttpGet("LatesSportsProgram")]
        [AllowAnonymous]
        public async Task<ActionResult<List<SportsProgram>>> LatesSportsProgram()
        {
            return Ok(await _context.TblSportsProgram.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
        }

        [HttpPost("AddSportsProgram")]
        public async Task<ActionResult<SportsProgram>> AddSportsProgram([FromForm] SportsProgram SportsProgram)
        {
            SportsProgram.Id = string.IsNullOrWhiteSpace(SportsProgram.Id) ? CommonMethods.Id_Guid() : SportsProgram.Id;
            await _context.TblSportsProgram.AddAsync(SportsProgram);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ البرنامج الرياضي." });
            }

            return Ok(SportsProgram);
        }

        [HttpDelete("DeleteSportsProgram/{id}")]
        public async Task<ActionResult<SportsProgram>> DeleteSportsProgram(string id)
        {
            SportsProgram? item = await _context.TblSportsProgram.Include(s => s.Services).FirstOrDefaultAsync(s => s.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, item.Services?.UserId))
            {
                return Forbid();
            }

            try
            {
                _context.TblSportsProgram.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف البرنامج الرياضي." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<SportsProgram>>> DeleteMultiSportsProgram([FromForm] string[] ids)
        {
            var plist = new List<SportsProgram>();
            foreach (string id in ids)
            {
                var program = await _context.TblSportsProgram.Include(s => s.Services).FirstOrDefaultAsync(s => s.Id == id);
                if (program == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, program.Services?.UserId))
                {
                    return Forbid();
                }
                plist.Add(program);
            }

            try
            {
                _context.TblSportsProgram.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف البرامج الرياضية المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditSportsProgram/{id}")]
        public async Task<ActionResult<SportsProgram>> EditSportsProgram(string id, SportsProgram SportsProgram)
        {
            var existing = await _context.TblSportsProgram.AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new { p.Id, OwnerId = p.Services != null ? p.Services.UserId : null })
                .FirstOrDefaultAsync();
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.OwnerId))
            {
                return Forbid();
            }

            SportsProgram.Id = id;
            _context.Entry(SportsProgram).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل البرنامج الرياضي." });
            }

            return Ok(SportsProgram);
        }

        [HttpPost]
        [Route("SearchForSportsProgram")]
        [AllowAnonymous]
        public async Task<ActionResult> SearchForSportsProgram([FromBody] SportProgramQueryParamters exqParameters)
        {
            return Ok(await _repoprogram.SearchSportsProgram(exqParameters));
        }

        [HttpGet("AddFavoritesSportsProgram/{id}")]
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
                "نظام رياضي",
                f => f.ServicesId == id,
                f => f.ServicesId = id);

            return Ok(state);
        }

        [HttpGet("UpdateTraking/{id}")]
        [Authorize]
        public async Task<ActionResult<bool>> UpdateTraking(string id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized();
            }

            Tracking? tracking = await _repoTraking.GetByIDAsync(id);
            if (tracking is null)
            {
                return NotFound();
            }

            var ownerId = tracking.Order_Details?.Order?.UserId;
            bool isAdminOrExpert = User.HasClaim(c => c.Type == Database.Admin && c.Value == "true")
                || User.HasClaim(c => c.Type == Database.Expert && c.Value == "true");

            if (ownerId != currentUserId && !isAdminOrExpert)
            {
                return Forbid();
            }

            tracking.Iscomplete = !tracking.Iscomplete;
            await _repoTraking.UpdateEntityAsync(tracking);
            return Ok(tracking.Iscomplete);
        }
    }
}