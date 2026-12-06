using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class HealthyApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoHealthyRecipe _repoHealthyRecipe;
        private readonly IRepoFavorite _IRepoFavorite;

        public HealthyApiController(LiaqatiDBContext context, IRepoHealthyRecipe repoHealthyRecipe, IRepoFavorite iRepoFavorite)
        {
            _context = context;
            _repoHealthyRecipe = repoHealthyRecipe;
            _IRepoFavorite = iRepoFavorite;
        }

        [HttpGet("AllHealthyRecipe")]
        [AllowAnonymous]
        public async Task<ActionResult<List<HealthyRecipe>>> GetAllHealthyRecipe()
        {
            return Ok(await _context.TblHealthyRecipe.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetHealthyRecipeById/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<HealthyRecipe>> GetHealthyRecipeById(string id)
        {
            var recipe = await _context.TblHealthyRecipe.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
            if (recipe == null) return NotFound();
            return Ok(recipe);
        }

        [HttpGet("LatesHealthyRecipe")]
        [AllowAnonymous]
        public async Task<ActionResult<List<HealthyRecipe>>> HealthyRecipeExercise()
        {
            return Ok(await _context.TblHealthyRecipe.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<HealthyRecipe>> AddArticles([FromForm] HealthyRecipe HealthyRecipe)
        {
            HealthyRecipe.Id = string.IsNullOrWhiteSpace(HealthyRecipe.Id) ? CommonMethods.Id_Guid() : HealthyRecipe.Id;
            await _context.TblHealthyRecipe.AddAsync(HealthyRecipe);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ الوصفة الصحية." });
            }

            return Ok(HealthyRecipe);
        }

        [HttpDelete("DeleteHealthyRecipe/{id}")]
        public async Task<ActionResult<HealthyRecipe>> DeleteHealthyRecipe(string id)
        {
            var item = await _context.TblHealthyRecipe.FindAsync(id);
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
                _context.TblHealthyRecipe.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الوصفة." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<HealthyRecipe>>> DeleteMultiExercise([FromForm] string[] ids)
        {
            var plist = new List<HealthyRecipe>();
            foreach (string id in ids)
            {
                var recipe = await _context.TblHealthyRecipe.FindAsync(id);
                if (recipe == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, recipe.UserId))
                {
                    return Forbid();
                }
                plist.Add(recipe);
            }

            try
            {
                _context.TblHealthyRecipe.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الوصفات المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditHealthyRecipe/{id}")]
        public async Task<ActionResult<HealthyRecipe>> EditExercise(string id, HealthyRecipe HealthyRecipe)
        {
            var existing = await _context.TblHealthyRecipe.AsNoTracking()
                .Where(h => h.Id == id)
                .Select(h => new { h.Id, h.UserId })
                .FirstOrDefaultAsync();
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.UserId))
            {
                return Forbid();
            }

            HealthyRecipe.Id = id;
            _context.Entry(HealthyRecipe).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل الوصفة." });
            }

            return Ok(HealthyRecipe);
        }

        [HttpPost]
        [Route("searchforHealty")]
        [AllowAnonymous]
        public async Task<ActionResult> Search([FromBody] HealthyRecipeQueryParamters exqParameters)
        {
            return Ok(await _repoHealthyRecipe.SearchHealty(exqParameters));
        }

        [HttpGet("AddFavoritesToHealthy/{id}")]
        [Authorize]
        public async Task<ActionResult<string>> AddFavoritesToHealthy(string id)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid) || string.IsNullOrWhiteSpace(id))
            {
                return Unauthorized();
            }

            string state = await _IRepoFavorite.ToggleUserFavoriteAsync(
                userid,
                id,
                "وصفات",
                f => f.HealthyRecipeId == id,
                f => f.HealthyRecipeId = id);

            return Ok(state);
        }
    }
}