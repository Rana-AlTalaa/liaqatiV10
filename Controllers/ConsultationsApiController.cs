using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Database.ManagerPolicy)]
    public class ConsultationApiController : ControllerBase
    {
        private readonly LiaqatiDBContext _context;
        private readonly IRepoConsultation _repoConsultation;

        public ConsultationApiController(LiaqatiDBContext context, IRepoConsultation repoConsultation)
        {
            _context = context;
            _repoConsultation = repoConsultation;
        }

        [HttpGet("AllConsultation")]
        public async Task<ActionResult<List<Consultation>>> GetAllConsultation()
        {
            return Ok(await _context.TblConsultation.AsNoTracking().ToListAsync());
        }

        [HttpGet("GetConsultationById/{id}")]
        public async Task<ActionResult<Consultation>> GetConsultationById(string id)
        {
            var item = await _context.TblConsultation.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("LatesConsultation")]
        public async Task<ActionResult<List<Consultation>>> ConsultationExercise()
        {
            return Ok(await _context.TblConsultation.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Consultation>> AddArticles([FromForm] Consultation Consultation)
        {
            Consultation.Id = string.IsNullOrWhiteSpace(Consultation.Id) ? CommonMethods.Id_Guid() : Consultation.Id;
            await _context.TblConsultation.AddAsync(Consultation);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ الاستشارة." });
            }

            return Ok(Consultation);
        }

        [HttpDelete("DeleteConsultation/{id}")]
        public async Task<ActionResult<Consultation>> DeleteConsultation(string id)
        {
            Consultation? item = await _context.TblConsultation.FindAsync(id);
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
                _context.TblConsultation.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الاستشارة." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteToList")]
        public async Task<ActionResult<List<Consultation>>> DeleteMultiExercise([FromForm] string[] ids)
        {
            var plist = new List<Consultation>();
            foreach (string id in ids)
            {
                var consultation = await _context.TblConsultation.FindAsync(id);
                if (consultation == null)
                {
                    return NotFound();
                }
                if (!AdminAccess.CanManage(User, consultation.UserId))
                {
                    return Forbid();
                }
                plist.Add(consultation);
            }

            try
            {
                _context.TblConsultation.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الاستشارات المحددة." });
            }

            return Ok(plist);
        }

        [HttpPut("EditConsultation/{id}")]
        public async Task<ActionResult<Consultation>> EditExercise(string id, Consultation Consultation)
        {
            var existing = await _context.TblConsultation.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new { c.Id, c.UserId })
                .FirstOrDefaultAsync();
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.UserId))
            {
                return Forbid();
            }

            Consultation.Id = id;
            _context.Entry(Consultation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر تعديل الاستشارة." });
            }

            return Ok(Consultation);
        }

        [HttpPost]
        [Route("searchforCons")]
        [AllowAnonymous]
        public async Task<ActionResult> Search([FromBody] ConsultationQueryParamters exqParameters)
        {
            return Ok(await _repoConsultation.Searchconsult(exqParameters));
        }

        [HttpGet("GetConsultationWithUser/{id}")]
        public async Task<ActionResult<Consultation>> GetConsultationWithUser(string id)
        {
            var cons = await _repoConsultation.GetByIDAsync(id);
            if (cons == null) return NotFound();
            return Ok(cons);
        }
    }
}