#nullable disable
namespace liaqatiV10.Pages.Consultations
{
    public class MyConsultationsModel : PageModel
    {
        private readonly IRepoConsultation _repocons;
        private readonly UserManager<User> _userManager;

        public MyConsultationsModel(IRepoConsultation repocons, UserManager<User> userManager)
        {
            _repocons = repocons;
            _userManager = userManager;
        }

        public List<Consultation> ListOfConsultations { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            ListOfConsultations = await _repocons.GetUserConsultationsAsync(user.Id);
            return Page();
        }
    }
}
