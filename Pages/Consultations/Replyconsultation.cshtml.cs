#nullable disable
using Microsoft.AspNetCore.Identity;

namespace liaqatiV10.Pages.Consultations
{
    public class ReplyconsultationModel : PageModel
    {
        private readonly IRepoConsultation _repocons;
        private readonly UserManager<User> _userManager;
        private readonly MyEmailService _emailService;
        private readonly NotificationService _notifications;

        public ReplyconsultationModel(IRepoConsultation repocons, UserManager<User> userManager, MyEmailService emailService, NotificationService notifications)
        {
            _repocons = repocons;
            _userManager = userManager;
            _emailService = emailService;
            _notifications = notifications;
        }

        public string Message { get; set; }
        public Consultation Cons { get; set; }
        public List<Replyconsultation> Repcons { get; set; }

        public bool CanReply { get; set; }

        [BindProperty]
        public Replyconsultation NewReply { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id != null)
            {
                Cons = await _repocons.GetByIDAsync(id);
                if (Cons != null)
                {
                    // عدّاد المشاهدات: يزيد مع كل فتح للشات (الكيان مُتتبَّع فالحفظ يُثبِت الزيادة)
                    Cons.ViewsNumber++;
                    await _repocons.SaveAsync();

                    Repcons = await _repocons.GetAllReplyAsync(id);
                    CanReply = User.Identity?.IsAuthenticated == true;
                    return Page();
                }
            }
            Message = "NotFound";
            return Page();
        }

        public async Task<IActionResult> OnPostReplyAsync(string id)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null || string.IsNullOrEmpty(id))
            {
                return Challenge();
            }

            Cons = await _repocons.GetByIDAsync(id);
            if (Cons == null)
            {
                return NotFound();
            }

            // إعادة عرض الشات مع أخطاء التحقق إن وُجدت
            if (NewReply == null || string.IsNullOrWhiteSpace(NewReply.Reply))
            {
                Repcons = await _repocons.GetAllReplyAsync(id);
                ModelState.AddModelError("NewReply.Reply", "اكتب نص الرد.");
                return Page();
            }

            var reply = new Replyconsultation
            {
                Id = Guid.NewGuid().ToString(),
                CreatedDate = DateTime.Now,
                Reply = NewReply.Reply.Trim(),
                UserId = user.Id,
                consId = id
            };

            await _repocons.AddReplyAsync(reply);

            // إشعار صاحب الاستشارة بالبريد عند كل رد جديد (لا نُشعر صاحب الاستشارة إن كان هو الرادل)
            // فشل البريد لا يمنع حفظ الرد (MyEmailService يسجّل الخطأ ولا يرمي)
            if (Cons.User != null && !string.IsNullOrEmpty(Cons.User.Email) && Cons.User.Id != user.Id)
            {
                var chatUrl = $"{Request.Scheme}://{Request.Host}/Consultations/Replyconsultation/{id}";
                var replierName = string.Join(" ", new[] { user.Fname, user.Lname }.Where(s => !string.IsNullOrEmpty(s)));
                await _emailService.SendEmailAsync(
                    Cons.User.Email,
                    $"رد جديد على استشارتك: {Cons.Title}",
                    $"<div dir=\"rtl\" style=\"font-family:Segoe UI,Arial;text-align:right\">"
                    + $"<h2 style=\"color:#C272F1\">وصل رد جديد على استشارتك 🎉</h2>"
                    + $"<p><strong>{System.Web.HttpUtility.HtmlEncode(replierName)}</strong> ردّ على استشارتك "
                    + $"<strong>\"{System.Web.HttpUtility.HtmlEncode(Cons.Title)}\"</strong>:</p>"
                    + $"<blockquote style=\"background:#faf5fd;padding:12px;border-radius:8px\">{System.Web.HttpUtility.HtmlEncode(NewReply.Reply.Trim())}</blockquote>"
                    + $"<p><a href=\"{chatUrl}\" style=\"background-color:#C272F1;color:#fff;padding:10px 20px;border-radius:8px;text-decoration:none\">افتح الشات للاطلاع على الرد</a></p>"
                    + $"</div>");
            }

            // إشعار داخل الموقع لصاحب الاستشارة بكل رد جديد (لا نُشعِر الرادّل نفسه)
            if (!string.IsNullOrEmpty(Cons.UserId) && Cons.UserId != user.Id)
            {
                var replierName = string.Join(" ", new[] { user.Fname, user.Lname }.Where(s => !string.IsNullOrEmpty(s)));
                await _notifications.CreateAsync(Cons.UserId, "رد جديد", $"وصل رد جديد على استشارتك \"{Cons.Title}\" من {replierName}.");
            }

            TempData["ReplySuccess"] = true;
            return RedirectToPage(new { id });
        }
    }
}
