using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class OrderApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;

        public OrderApiController(LiaqatiDBContext context)
        {
            _context = context;
        }

        [HttpGet("AllOrder")]
        public async Task<ActionResult<List<Order>>> GetAllOrder()
        {
            return Ok(await _context.TblOrder.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetOrderById/{id}")]
        public async Task<ActionResult<Order>> GetOrderById(string id)
        {
            var order = await _context.TblOrder.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet("LatesOrder")]
        public async Task<ActionResult<List<Order>>> LatesOrder()
        {
            return Ok(await _context.TblOrder.AsNoTracking().OrderByDescending(x => x.OrderDate).ToListAsync());
        }

        [HttpPost("AddOrder")]
        public async Task<ActionResult<Order>> AddOrder([FromForm] Order Order)
        {
            Order.Id = string.IsNullOrWhiteSpace(Order.Id) ? CommonMethods.Id_Guid() : Order.Id;
            await _context.TblOrder.AddAsync(Order);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ الطلب." });
            }

            return Ok(Order);
        }

        [HttpDelete("DeleteOrder/{id}")]
        public async Task<ActionResult<Order>> DeleteOrder(string id)
        {
            Order? item = await _context.TblOrder.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            try
            {
                _context.TblOrder.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الطلب." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Order>>> DeleteMultiSportsProgram([FromForm] string[] ids)
        {
            var plist = new List<Order>();
            foreach (string id in ids)
            {
                var order = await _context.TblOrder.FindAsync(id);
                if (order == null)
                {
                    return NotFound();
                }
                plist.Add(order);
            }

            try
            {
                _context.TblOrder.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الطلبات المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditOrder/{id}")]
        public async Task<ActionResult<Order>> EditSportsProgram(string id, Order Order)
        {
            if (!await _context.TblOrder.AnyAsync(o => o.Id == id))
            {
                return NotFound();
            }

            Order.Id = id;
            _context.Entry(Order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل الطلب." });
            }

            return Ok(Order);
        }
    }
}