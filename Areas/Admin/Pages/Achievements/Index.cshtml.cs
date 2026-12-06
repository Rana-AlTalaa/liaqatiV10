using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Achievements
{
    public class IndexModel : PageModel
    {
        private readonly IRepoAchievement _repoAchievement;

        public IndexModel(IRepoAchievement repoAchievement)
        {
            _repoAchievement = repoAchievement;
        }

        public IList<Achievement> Achievements { get; set; } = new List<Achievement>();

        public async Task OnGetAsync()
        {
            if (_repoAchievement != null)
            {
                Achievements = (await _repoAchievement.GetAllAsync()).ToList();
            }
        }

        public async Task<IActionResult> OnPostAsync(string? Id)
        {
            if (string.IsNullOrWhiteSpace(Id) || _repoAchievement == null)
            {
                return NotFound();
            }

            var achievement = await _repoAchievement.GetByIDAsync(Id);
            if (achievement == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, achievement.UserId))
            {
                return Forbid();
            }

            await _repoAchievement.DeleteEntityAsync(achievement);
            return RedirectToPage("./Index");
        }
    }
}
