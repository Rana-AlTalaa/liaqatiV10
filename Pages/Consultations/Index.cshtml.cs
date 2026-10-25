#nullable disable

using Microsoft.AspNetCore.Identity;

namespace liaqatiV10.Pages.Consultations
{
    public class IndexModel : PageModel
    {
        private readonly IRepoConsultation _repocons;
        private readonly UserManager<User> _userManager;

        public IndexModel(IRepoConsultation repocons, UserManager<User> userManager)
        {
            _repocons = repocons;
            _userManager = userManager;
        }




        [BindProperty(SupportsGet = true)]
        public ConsultationQueryParamters Parameters { get; set; }

        public QueryPageResult<Consultation> queryPageResult { get; set; }


        public IEnumerable<SelectListItem> SortList { get; set; } = new List<SelectListItem> {
            new SelectListItem(){Value="oldest",Text="الاقدم"},
            new SelectListItem(){Value="newst",Text="الاحدث"},
              };
        public IEnumerable<SelectListItem> TypeList { get; set; } = new List<SelectListItem> {
            new SelectListItem(){Value="13",Text="تغذية"},
            new SelectListItem(){Value="14",Text="لياقة بدنية"},
              };

        public class NewConsultationVM
        {
            [Required(ErrorMessage = " عنوان السؤال مطلوب"), StringLength(200)]
            [Display(Name = "عنوان السؤال")]
            public string? Title { get; set; }

            [Required(ErrorMessage = " نص السؤال مطلوب"), StringLength(2000, MinimumLength = 10, ErrorMessage = "اكتب سؤالك ويجب أن يكون على الأقل 10 أحرف")]
            [Display(Name = "نص السؤال")]
            public string? Description { get; set; }

            [Required(ErrorMessage = " اختر نوع الاستشارة")]
            [Display(Name = "نوع الاستشارة")]
            public string? CategoryId { get; set; }
        }

        [BindProperty]
        public NewConsultationVM NewConsultation { get; set; }

        public bool IsSignedInUser => User.Identity?.IsAuthenticated == true;

        public async Task<IActionResult> OnPostAskAsync()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                queryPageResult = await _repocons.Searchconsult(Parameters);
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var cons = new Consultation
            {
                Id = Guid.NewGuid().ToString(),
                CreatedDate = DateTime.Now,
                Title = NewConsultation.Title,
                Description = NewConsultation.Description,
                CategoryId = NewConsultation.CategoryId,
                UserId = user.Id,
                ViewsNumber = 0
            };

            await _repocons.AddEntityAsync(cons);
            TempData["AskSuccess"] = true;
            return RedirectToPage();
        }

        public async Task OnGetAsync()
        {
            queryPageResult = await _repocons.Searchconsult(Parameters);
        }


    }
}
