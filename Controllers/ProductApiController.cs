using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class ProductApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoProducts _repository;

        public ProductApiController(LiaqatiDBContext context, IRepoProducts repository)
        {
            _context = context;
            _repository = repository;
        }

        [HttpGet("AllProduct")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Product>>> GetAllProduct()
        {
            return Ok(await _context.TblProducts.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetProductsById/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Product>> GetProductsById(string id)
        {
            var product = await _context.TblProducts.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet("GetProductsByCatId/{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Product>>> GetProductsByCatId(string id)
        {
            var list = await _context.TblProducts
                .Include(p => p.Services)
                .AsNoTracking()
                .Where(x => x.Services != null && x.Services.CategoryId == id)
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("LatesProducts")]
        [AllowAnonymous]
        public async Task<ActionResult<List<Product>>> LatesProducts()
        {
            return Ok(await _context.TblProducts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Product>> AddProducts([FromForm] Product Products)
        {
            Products.Id = string.IsNullOrWhiteSpace(Products.Id) ? CommonMethods.Id_Guid() : Products.Id;
            await _context.TblProducts.AddAsync(Products);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ المنتج." });
            }
            return Ok(Products);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<Product>> DeleteProducts(string id)
        {
            var item = await _context.TblProducts.Include(p => p.Services).FirstOrDefaultAsync(p => p.Id == id);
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
                _context.TblProducts.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف المنتج." });
            }
            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Product>>> DeleteMultiProducts([FromForm] string[] ids)
        {
            var plist = new List<Product>();
            foreach (var id in ids)
            {
                var product = await _context.TblProducts.Include(p => p.Services).FirstOrDefaultAsync(p => p.Id == id);
                if (product == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, product.Services?.UserId))
                {
                    return Forbid();
                }
                plist.Add(product);
            }
            try
            {
                _context.TblProducts.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف المنتجات المحددة." });
            }
            return Ok(plist);
        }

        [HttpPut("EditProducts/{id}")]
        public async Task<ActionResult<Product>> EditProducts(string id, Product Products)
        {
            var existing = await _context.TblProducts.AsNoTracking()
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

            Products.Id = id;
            _context.Entry(Products).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل المنتج." });
            }
            return Ok(Products);
        }

        [HttpPost]
        [Route("SearchForProduct")]
        [AllowAnonymous]
        public async Task<ActionResult> SearchForProduct([FromBody] ProductQueryParamters Parameters)
        {
            QueryPageResult<ProductVM> queryPageResult = await _repository.SearchProductVM(Parameters);
            return Ok(queryPageResult);
        }
    }
}