using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class RateApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;

        public RateApiController(LiaqatiDBContext context)
        {
            _context = context;
        }

        [HttpGet("AllRate")]
        public async Task<ActionResult<List<Rate>>> GetAllOrder()
        {
            return Ok(await _context.TblRate.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetRateById/{id}")]
        public async Task<ActionResult<Rate>> GetRateById(string id)
        {
            var rate = await _context.TblRate.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (rate == null) return NotFound();
            return Ok(rate);
        }

        [HttpGet("LatesRate")]
        public async Task<ActionResult<List<Rate>>> LatesRate()
        {
            return Ok(await _context.TblRate.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
        }

        [HttpPost("AddRate")]
        [Authorize]
        public async Task<ActionResult<Rate>> AddRate([FromForm] Rate Rate)
        {
            Rate.Id = string.IsNullOrWhiteSpace(Rate.Id) ? CommonMethods.Id_Guid() : Rate.Id;
            await _context.TblRate.AddAsync(Rate);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ التقييم." });
            }

            return Ok(Rate);
        }
    }
}