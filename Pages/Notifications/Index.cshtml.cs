#nullable disable
using liaqatiV10.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace liaqatiV10.Pages.Notifications
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IRepoNotification _repoNotification;

        public IndexModel(IRepoNotification repoNotification)
        {
            _repoNotification = repoNotification;
        }

        // تصنيف الإشعارات: اليوم / الأمس / الباقي
        public VMListNotification List { get; set; } = new VMListNotification();

        // كانت الصفحة تعرض إشعارات أي مستخدم عبر ?id= — الآن من الجلسة دائماً
        public async Task OnGet()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return;
            }

            List<Notification> userNotifications = await _repoNotification.GetByUserAsync(currentUserId);

            List.Today = userNotifications.Where(n => n.DATE.Date == DateTime.Today).ToList();
            List.yesterday = userNotifications.Where(n => n.DATE.Date == DateTime.Today.AddDays(-1)).ToList();
            List.Other = userNotifications
                .Where(n => n.DATE.Date != DateTime.Today && n.DATE.Date != DateTime.Today.AddDays(-1))
                .ToList();
        }

        // تعليم كل إشعارات المستخدم كمقروءة (يصفّر عدّاد الجرس)
        public async Task<IActionResult> OnPostMarkAllRead()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(currentUserId))
            {
                List<Notification> userNotifications = await _repoNotification.GetByUserAsync(currentUserId);
                foreach (var notification in userNotifications.Where(n => !n.IsRead))
                {
                    notification.IsRead = true;
                    await _repoNotification.UpdateEntityAsync(notification);
                }
            }

            return RedirectToPage();
        }
    }
}
