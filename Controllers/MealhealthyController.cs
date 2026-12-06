using Microsoft.AspNetCore.Authorization;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class MealhealthyController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;

        public MealhealthyController(LiaqatiDBContext context)
        {
            _context = context;
        }

        [HttpGet("AllMealhealthy")]
        public async Task<ActionResult<List<Meal_Healthy>>> GetAllMealhealthy()
        {
            return Ok(await _context.TblMeal_Healthy.AsNoTracking().ToListAsync());
        }

        [HttpGet("AllMealhealthies/{id}")]
        public async Task<ActionResult<List<Meal_Healthy>>> GetAllMealhealthyByMealId(string id)
        {
            var list = await _context.TblMeal_Healthy.AsNoTracking().Where(p => p.MealPlansId == id).ToListAsync();
            return Ok(list);
        }

        [HttpPost("AddMealhealthy")]
        public async Task<ActionResult<Meal_Healthy>> AddMealhealthy([FromBody] vmMeal_Healthy vmMeal_Healthy)
        {
            if (vmMeal_Healthy == null)
            {
                return BadRequest();
            }

            Meal_Healthy Meal_Healthy = new()
            {
                Id = string.IsNullOrWhiteSpace(vmMeal_Healthy.Id) ? CommonMethods.Id_Guid() : vmMeal_Healthy.Id,
                HealthyRecdpeId = vmMeal_Healthy.HealthyRecdpeId,
                MealPlansId = vmMeal_Healthy.MealPlansId,
                Day = vmMeal_Healthy.Day,
                Week = vmMeal_Healthy.Week
            };

            await _context.TblMeal_Healthy.AddAsync(Meal_Healthy);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر إضافة الوصفة للنظام الغذائي." });
            }

            return Ok(Meal_Healthy);
        }
    }
}