using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class IngredentApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;

        public IngredentApiController(LiaqatiDBContext context)
        {
            _context = context;
        }

        [HttpGet("AllIngredent")]
        public async Task<ActionResult<List<Ingredent>>> GetAllIngredent()
        {
            return Ok(await _context.TblIngredent.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetIngredentById/{id}")]
        public async Task<ActionResult<Ingredent>> GetIngredentById(string id)
        {
            var item = await _context.TblIngredent.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("LatesIngredent")]
        public async Task<ActionResult<List<Ingredent>>> LatesIngredent()
        {
            return Ok(await _context.TblIngredent.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
        }

        [HttpPost("AddIngredent")]
        public async Task<ActionResult<Ingredent>> AddOrder([FromForm] Ingredent Ingredent)
        {
            Ingredent.Id = string.IsNullOrWhiteSpace(Ingredent.Id) ? CommonMethods.Id_Guid() : Ingredent.Id;
            await _context.TblIngredent.AddAsync(Ingredent);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ المكوّن." });
            }

            return Ok(Ingredent);
        }

        [HttpDelete("DeleteIngredent/{id}")]
        public async Task<ActionResult<Ingredent>> DeleteIngredent(string id)
        {
            Ingredent? item = await _context.TblIngredent.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            try
            {
                _context.TblIngredent.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف المكوّن." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Ingredent>>> DeleteMultiIngredent([FromForm] string[] ids)
        {
            var plist = new List<Ingredent>();
            foreach (string id in ids)
            {
                var ing = await _context.TblIngredent.FindAsync(id);
                if (ing == null)
                {
                    return NotFound();
                }
                plist.Add(ing);
            }

            try
            {
                _context.TblIngredent.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف المكوّنات المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditIngredent/{id}")]
        public async Task<ActionResult<Ingredent>> EditIngredent(string id, Ingredent Ingredent)
        {
            if (!await _context.TblIngredent.AnyAsync(i => i.Id == id))
            {
                return NotFound();
            }

            Ingredent.Id = id;
            _context.Entry(Ingredent).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل المكوّن." });
            }

            return Ok(Ingredent);
        }
    }
}