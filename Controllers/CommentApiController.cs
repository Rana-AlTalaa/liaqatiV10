using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class CommentApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;

        public CommentApiController(LiaqatiDBContext context)
        {
            _context = context;
        }

        [HttpGet("AllComment")]
        public async Task<ActionResult<List<Comments>>> GetAllOrder()
        {
            return Ok(await _context.TblComment.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetCommentsById/{id}")]
        public async Task<ActionResult<Comments>> GetCommentsById(string id)
        {
            var comment = await _context.TblComment.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();
            return Ok(comment);
        }

        [HttpGet("LatesComments")]
        public async Task<ActionResult<List<Comments>>> LatesComments()
        {
            return Ok(await _context.TblComment.AsNoTracking().OrderByDescending(x => x.Date).ToListAsync());
        }

        [HttpPost("AddComments")]
        [Authorize]
        public async Task<ActionResult<Comments>> AddComments([FromForm] Comments Comments)
        {
            Comments.Id = string.IsNullOrWhiteSpace(Comments.Id) ? CommonMethods.Id_Guid() : Comments.Id;
            await _context.TblComment.AddAsync(Comments);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ التعليق." });
            }

            return Ok(Comments);
        }

        [HttpDelete("DeleteComments/{id}")]
        public async Task<ActionResult<Comments>> DeleteComments(string id)
        {
            Comments? item = await _context.TblComment.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            try
            {
                _context.TblComment.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف التعليق." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Comments>>> DeleteMultiComments([FromForm] string[] ids)
        {
            var plist = new List<Comments>();
            foreach (string id in ids)
            {
                var comment = await _context.TblComment.FindAsync(id);
                if (comment == null)
                {
                    return NotFound();
                }
                plist.Add(comment);
            }

            try
            {
                _context.TblComment.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف التعليقات المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditComments/{id}")]
        public async Task<ActionResult<Comments>> EditComments(string id, Comments Comments)
        {
            if (!await _context.TblComment.AnyAsync(c => c.Id == id))
            {
                return NotFound();
            }

            Comments.Id = id;
            _context.Entry(Comments).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل التعليق." });
            }

            return Ok(Comments);
        }
    }
}