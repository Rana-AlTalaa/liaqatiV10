namespace liaqatiV10.Areas.Admin.Pages.Profile
{
    [Authorize()]
    public class IndexModel : PageModel
    {
        readonly IRepoUser _IRepoUser;
        readonly UserManager<User> _usermangaer;
        readonly SignInManager<User> _SignInManager;
        public IRepoNotification _repoNotification;



        public IndexModel(IRepoUser IRepoUser, UserManager<User> usermangaer, SignInManager<User> signInManager, IRepoNotification repoNotification)
        {
            _IRepoUser = IRepoUser;
            _usermangaer = usermangaer;
            _SignInManager = signInManager;
            _repoNotification = repoNotification;
        }

        [BindProperty]
        public Notification Notifications { get; set; }
        public IList<Notification> lstNotifications { get; set; } = default!;



        [BindProperty(SupportsGet = true)]
        public VMListNotification List { get; set; } = new VMListNotification();





        [BindProperty(SupportsGet = true)]
        public User? user { get; set; }






        [BindProperty(SupportsGet = true)]
        public ChangePassWord? model { get; set; }





        public async Task<IActionResult> OnPostDeleteAsync(string? id)
        {
            if (id == null || _repoNotification == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notifications = await _repoNotification.GetByIDAsync(id);

            // حماية: لا يجوز حذف إشعارات مستخدم آخر
            if (notifications == null || notifications.UserId != currentUserId)
            {
                return NotFound();
            }

            Notifications = notifications;
            await _repoNotification.DeleteEntityAsync(Notifications);

            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userid == null)
            {
                return Challenge();
            }

            user = await _IRepoUser.GetByIDAsync(userid);

            if (user == null)
            {
                return NotFound();
            }

            if (_repoNotification != null)
            {
                // استعلام من القاعدة مباشرة بدل جلب كل الإشعارات والفلترة في الذاكرة
                List<Notification> List2 = await _repoNotification.GetByUserAsync(userid);
                List.Today = List2.Where(n => n.DATE == DateTime.Today).ToList();
                List.yesterday = List2.Where(n => n.DATE == DateTime.Today.AddDays(-1)).ToList();
                // "أخرى" = كل الإشعارات غير تاريخ اليوم وأمس
                List.Other = List2.Where(n => n.DATE != DateTime.Today && n.DATE != DateTime.Today.AddDays(-1)).ToList();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateProfile()
        {
            if (!ModelState.IsValid || user == null)
            {
                return Page();
            }

            // حماية من IDOR: نحدّث بيانات المستخدم الحالي فقط لا المعرّف القادم من النموذج
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user1 = await _IRepoUser.GetByIDAsync(currentUserId);

            if (user1 == null)
            {
                return NotFound();
            }

            user1.Fname = user.Fname;
            user1.Lname = user.Lname;
            user1.Height = user.Height;
            user1.Wieght = user.Wieght;
            user1.Specialization = user.Specialization;
            user1.DateOfBirth = user.DateOfBirth;
            user1.PhoneNumber = user.PhoneNumber;




            await _IRepoUser.UpdateEntityAsync(user1);



            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostChangePassword()
        {

            if (model != null)
            {

                var user = await _usermangaer.GetUserAsync(User);

                IdentityResult identityResult = await _usermangaer.ChangePasswordAsync(user, model.CurrentPassword, model.Password);
                if (identityResult.Succeeded)
                {
                    await _SignInManager.RefreshSignInAsync(user);
                    return Page();

                }
                else
                {
                    foreach (var item in identityResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, item.Description);
                    }

                    // إبقاء المستخدم في الصفحة ليرى أخطاء تغيير كلمة المرور
                    return Page();
                }

            }
            return RedirectToPage();



        }



    }
}
