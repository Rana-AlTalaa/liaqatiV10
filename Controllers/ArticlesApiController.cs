using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class ArticlesApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoArticles _repository;
        private readonly IRepoFavorite _IRepoFavorite;

        public ArticlesApiController(LiaqatiDBContext context, IRepoArticles repository, IRepoFavorite iRepoFavorite)
        {
            _context = context;
            _repository = repository;
            _IRepoFavorite = iRepoFavorite;
        }

        [HttpGet("AllArticles")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Article>>> GetAllArticles()
        {
            return Ok(await _context.TblArticles.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetArticlesById/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Article>> GetArticlesById(string id)
        {
            var article = await _context.TblArticles.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            if (article == null) return NotFound();
            return Ok(article);
        }

        [HttpGet("LatesArticles")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Article>>> LatesArticles()
        {
            return Ok(await _context.TblArticles.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync());
        }

        [HttpGet("GetArticlesWithLoadMore")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Article>>> GetArticlesWithLoadMore(int page = 1, int size = 4)
        {
            if (_context.TblArticles == null)
            {
                return NotFound();
            }
            if (page < 1) page = 1;
            if (size < 1 || size > 50) size = 4;

            return Ok((await _repository.GetAllAsync()).Skip((page - 1) * size).Take(size));
        }

        [HttpPost]
        public async Task<ActionResult<Article>> AddArticles([FromForm] Article Articles)
        {
            Articles.Id = string.IsNullOrWhiteSpace(Articles.Id) ? CommonMethods.Id_Guid() : Articles.Id;
            await _context.TblArticles.AddAsync(Articles);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ المقال." });
            }

            return Ok(Articles);
        }

        [HttpDelete("DeleteArticles/{id}")]
        public async Task<ActionResult<Article>> DeleteArticles(string id)
        {
            Article? item = await _context.TblArticles.FindAsync(id);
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
                _context.TblArticles.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف المقال." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Article>>> DeleteMultiArticles([FromForm] string[] ids)
        {
            var plist = new List<Article>();
            foreach (string id in ids)
            {
                var article = await _context.TblArticles.FindAsync(id);
                if (article == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, article.UserId))
                {
                    return Forbid();
                }
                plist.Add(article);
            }

            try
            {
                _context.TblArticles.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف المقالات المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditArticles/{id}")]
        public async Task<ActionResult<Article>> EditArticles(string id, Article Articles)
        {
            var existing = await _context.TblArticles.AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new { a.Id, a.UserId })
                .FirstOrDefaultAsync();
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.UserId))
            {
                return Forbid();
            }

            Articles.Id = id;
            _context.Entry(Articles).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل المقال." });
            }

            return Ok(Articles);
        }

        [HttpGet("AddFavoritesToArticles/{id}")]
        [Authorize]
        public async Task<ActionResult<string>> AddFavoritesToArticles(string id)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userid) || string.IsNullOrWhiteSpace(id))
            {
                return Unauthorized();
            }

            string state = await _IRepoFavorite.ToggleUserFavoriteAsync(
                userid,
                id,
                "مقالات",
                f => f.ArticleId == id,
                f => f.ArticleId = id);

            return Ok(state);
        }
    }
}