using liaqatiV10.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    // كل نقاط النهاية تتطلب تسجيلاً، وكل النتائج محصورة بتشكيلة صاحب الجلسة
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationApiController : ControllerBase
    {
        readonly LiaqatiDBContext _context;
        readonly NotificationService _notifications;

        public NotificationApiController(LiaqatiDBContext context, NotificationService notifications)
        {
            _context = context;
            _notifications = notifications;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        private bool IsAdmin => User.HasClaim(c => c.Type == Database.Admin && c.Value == "true");

        // إشعارات المستخدم الحالي فقط (كانت تُعيد جدول المستخدمين كاملاً)
        [HttpGet("AllNotification")]
        public async Task<ActionResult<List<Notification>>> GetAllNotification()
        {
            return Ok(await _context.TblNotification.AsNoTracking()
                .Where(n => n.UserId == CurrentUserId)
                .OrderByDescending(n => n.DATE).ThenByDescending(n => n.Time)
                .ToListAsync());
        }

        [HttpGet("GetNotificationById/{id}")]
        public async Task<ActionResult<Notification>> GetNotificationById(string id)
        {
            var item = await _context.TblNotification.FirstOrDefaultAsync(n => n.Id == id);
            if (item == null)
            {
                return NotFound();
            }

            // صاحب الإشعار أو الأدمن فقط
            if (item.UserId != CurrentUserId && !IsAdmin)
            {
                return Forbid();
            }

            return Ok(item);
        }

        [HttpGet("LatesNotification")]
        public async Task<ActionResult<List<Notification>>> LatesNotification()
        {
            return Ok(await _context.TblNotification.AsNoTracking()
                .Where(n => n.UserId == CurrentUserId)
                .OrderByDescending(n => n.DATE).ThenByDescending(n => n.Time)
                .Take(10)
                .ToListAsync());
        }

        // عدّاد الجرس: عدد غير المقروءة لصاحب الجلسة
        [HttpGet("UnreadCount")]
        public Task<int> UnreadCount()
        {
            return _notifications.UnreadCountAsync(CurrentUserId);
        }

        // أحدث إشعارات صاحب الجلسة مع العدّاد — نقلة واحدة للجرس
        [HttpGet("BellData")]
        public async Task<ActionResult<object>> BellData()
        {
            var latest = await _notifications.LatestAsync(CurrentUserId, 5);

            // المدرب: جرسه ينبّه أيضاً لاستشارات المستخدمين التي لم يُرَدّ عليها بعد
            object? pendingConsultations = null;
            if (User.HasClaim(c => c.Type == Database.Expert && c.Value == "true"))
            {
                var pending = await _context.TblConsultation.AsNoTracking()
                    .Where(c => c.Replyconsultations == null || !c.Replyconsultations.Any())
                    .OrderByDescending(c => c.CreatedDate)
                    .Select(c => new { c.Id, c.Title, c.CreatedDate })
                    .ToListAsync();

                pendingConsultations = new
                {
                    count = pending.Count,
                    items = pending.Take(3).ToList()
                };
            }

            return Ok(new
            {
                unread = await _notifications.UnreadCountAsync(CurrentUserId),
                items = latest.Select(n => new { n.Id, n.Title, n.Text, n.IsRead, n.DATE, n.Time }),
                pendingConsultations
            });
        }

        [HttpPost("AddNotification")]
        public async Task<ActionResult<Notification>> AddNotification([FromForm] Notification Notification)
        {
            // المستخدم العادي لا يضيف إلا لنفسه؛ الأدمن يضيف لغيره
            if (!IsAdmin)
            {
                Notification.UserId = CurrentUserId;
            }

            Notification.Id = string.IsNullOrWhiteSpace(Notification.Id) ? Guid.NewGuid().ToString() : Notification.Id;
            Notification.DATE = DateTime.Today;
            Notification.Time = DateTime.Now;
            Notification.IsRead = false;

            await _context.TblNotification.AddAsync(Notification);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                return BadRequest(new { message = "تعذر حفظ الإشعار." });
            }

            return Ok(Notification);
        }

        // تعليم كل إشعارات صاحب الجلسة كمقروءة
        [HttpPost("MarkAllRead")]
        public async Task<IActionResult> MarkAllRead()
        {
            var count = await _notifications.MarkAllReadAsync(CurrentUserId);
            return Ok(new { marked = count });
        }

        [HttpDelete("DeleteNotification/{id}")]
        public async Task<ActionResult<Notification>> DeleteNotification(string id)
        {
            Notification? item = await _context.TblNotification.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            // لا حذف لإشعار غير مملوك للجلسة (الأدمن مستثنى)
            if (item.UserId != CurrentUserId && !IsAdmin)
            {
                return Forbid();
            }

            try
            {
                _context.TblNotification.Remove(item);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الإشعار." });
            }

            return Ok(item);
        }

        [HttpDelete("DeleteMultiNotification")]
        public async Task<ActionResult<List<Notification>>> DeleteMultiNotification([FromForm] string[] ids)
        {
            var plist = new List<Notification>();

            foreach (string id in ids)
            {
                var Notification = await _context.TblNotification.FindAsync(id);

                if (Notification == null)
                {
                    return NotFound();
                }

                if (Notification.UserId != CurrentUserId && !IsAdmin)
                {
                    return Forbid();
                }

                plist.Add(Notification);
            }

            try
            {
                _context.TblNotification.RemoveRange(plist);
                await _context.SaveChangesAsync();
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "تعذر حذف الإشعارات المحددة." });
            }

            return Ok(plist);
        }
    }
}
