using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class MealPlanApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoMealPlans _IRepoMealPlans;
        private readonly IRepoFavorite _IRepoFavorite;

        public MealPlanApiController(LiaqatiDBContext context, IRepoMealPlans iRepoMealPlans, IRepoFavorite iRepoFavorite)
        {
            _context = context;
            _IRepoMealPlans = iRepoMealPlans;
            _IRepoFavorite = iRepoFavorite;
        }

        [HttpGet("AllMealPlan")]
        [AllowAnonymous]
        public async Task<ActionResult<List<MealPlans>>> GetAllMealPlan()
        {
            return Ok(await _context.TblMealPlans.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetMealPlanById/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<MealPlans>> GetMealPlanById(string id)
        {
            var plan = await _context.TblMealPlans.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpGet("LatesMealPlans")]
        [AllowAnonymous]
        public async Task<ActionResult<List<MealPlans>>> LatesMealPlans()
        {
            return Ok(await _context.TblMealPlans.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
        }

        [HttpPost("AddMealPlans")]
        public async Task<ActionResult<MealPlans>> AddMealPlans([FromForm] MealPlans MealPlans)
        {
            MealPlans.Id = string.IsNullOrWhiteSpace(MealPlans.Id) ? CommonMethods.Id_Guid() : MealPlans.Id;
            await _context.TblMealPlans.AddAsync(MealPlans);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ النظام الغذائي." });
            }

            return Ok(MealPlans);
        }

        [HttpDelete("DeleteMealPlans/{id}")]
        public async Task<ActionResult<MealPlans>> DeleteMealPlans(string id)
        {
            var item = await _context.TblMealPlans.Include(m => m.Services).FirstOrDefaultAsync(m => m.Id == id);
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
                _context.TblMealPlans.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف النظام الغذائي." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteMultiMealPlans")]
        public async Task<ActionResult<List<MealPlans>>> DeleteMultiMealPlans([FromForm] string[] ids)
        {
            var plist = new List<MealPlans>();
            foreach (string id in ids)
            {
                var plan = await _context.TblMealPlans.Include(m => m.Services).FirstOrDefaultAsync(m => m.Id == id);
                if (plan == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, plan.Services?.UserId))
                {
                    return Forbid();
                }
                plist.Add(plan);
            }

            try
            {
                _context.TblMealPlans.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الأنظمة الغذائية المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("Edit/{id}")]
        public async Task<ActionResult<MealPlans>> EditMealPlans(string id, MealPlans MealPlans)
        {
            var existingOwner = await _context.TblMealPlans.AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new { m.Id, OwnerId = m.Services != null ? m.Services.UserId : null })
                .FirstOrDefaultAsync();
            if (existingOwner == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existingOwner.OwnerId))
            {
                return Forbid();
            }

            MealPlans.Id = id;
            _context.Entry(MealPlans).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل النظام الغذائي." });
            }

            return Ok(MealPlans);
        }

        [HttpPost]
        [Route("search")]
        [AllowAnonymous]
        public async Task<ActionResult> SearchForMealPlans([FromBody] MealPlansQueryParamters Parameters)
        {
            return Ok(await _IRepoMealPlans.SearchMealPlan(Parameters));
        }

        [HttpGet("CountExersie")]
        [AllowAnonymous]
        public ActionResult<VmMealsProgramDetails> CountExersie(string id, int week, int day)
        {
            var list = _IRepoMealPlans.GetMultiMeal_Healthy(id, week, day);
            var Count = list.Count;
            VmMealsProgramDetails Exer = new() { list = list, Count = Count };

            return Ok(Exer);
        }

        [HttpGet("AddFavoritesMealPlan/{id}")]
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
                "نظام غذائي",
                f => f.ServicesId == id,
                f => f.ServicesId = id);

            return Ok(state);
        }
    }
}