using System.Security.Claims;

namespace liaqatiV10.Services
{
    /// <summary>
    /// خدمة مركزية لكل ما يتعلق بإشعارات الموقع:
    /// توليد إشعار لمستخدم، توليد إشعار لكل الأدمن، عدّاد غير المقروءة،
    /// أحدث الإشعارات، وتعليمها كمقروءة.
    /// تفشل بهدوء (بدون استثناء) حتى لا تعطّل العمليّة الأساسية مثل حفظ الطلب.
    /// </summary>
    public class NotificationService
    {
        private readonly LiaqatiDBContext _context;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(LiaqatiDBContext context, UserManager<User> userManager, ILogger<NotificationService> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>ينشئ إشعاراً لمستخدم محدد ويحفظه. يعيد null عند الفشل فقط لتسجيله.</summary>
        public async Task<Notification?> CreateAsync(string userId, string title, string text)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            try
            {
                var notification = new Notification
                {
                    // النموذج يقيّد العنوان بـ 50 ح ركناً
                    Id = Guid.NewGuid().ToString(),
                    CreatedDate = DateTime.Now,
                    Title = title?.Length > 50 ? title[..50] : (title ?? "إشعار"),
                    Text = text ?? string.Empty,
                    DATE = DateTime.Today,
                    Time = DateTime.Now,
                    UserId = userId,
                    IsRead = false
                };

                _context.TblNotification.Add(notification);
                await _context.SaveChangesAsync();
                return notification;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "فشل إنشاء إشعار للمستخدم {UserId}", userId);
                return null;
            }
        }

        /// <summary>ينشئ إشعاراً لكل مستخدم يحمل ادّعاء الأدمن (Database.Admin = true).</summary>
        public async Task CreateForAdminsAsync(string title, string text)
        {
            try
            {
                var admins = await _userManager.GetUsersForClaimAsync(new Claim(Database.Admin, "true"));
                var today = DateTime.Today;
                var now = DateTime.Now;

                foreach (var admin in admins)
                {
                    _context.TblNotification.Add(new Notification
                    {
                        Id = Guid.NewGuid().ToString(),
                        CreatedDate = now,
                        Title = title?.Length > 50 ? title[..50] : (title ?? "إشعار"),
                        Text = text ?? string.Empty,
                        DATE = today,
                        Time = now,
                        UserId = admin.Id,
                        IsRead = false
                    });
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "فشل إنشاء إشعار للأدمن");
            }
        }

        /// <summary>عدد الإشعارات غير المقروءة لمستخدم.</summary>
        public Task<int> UnreadCountAsync(string userId)
        {
            return _context.TblNotification.AsNoTracking()
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        /// <summary>أحدث إشعارات مستخدم (لعرضه داخل الجرس أو القائمة).</summary>
        public Task<List<Notification>> LatestAsync(string userId, int count)
        {
            if (count < 1)
            {
                count = 1;
            }

            return _context.TblNotification.AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.DATE)
                .ThenByDescending(n => n.Time)
                .Take(count)
                .ToListAsync();
        }

        /// <summary>يعلّم كل إشعارات مستخدم كمقروءة.</summary>
        public async Task<int> MarkAllReadAsync(string userId)
        {
            return await _context.TblNotification
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }
    }
}
