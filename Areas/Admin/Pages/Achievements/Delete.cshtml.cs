using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Achievements
{
    public class DeleteModel : PageModel
    {
        private readonly IRepoAchievement _repoAchievement;

        public DeleteModel(IRepoAchievement repoAchievement)
        {
            _repoAchievement = repoAchievement;
        }

        [BindProperty]
        public Achievement Achievements { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var achievement = await _repoAchievement.GetByIDAsync(id);
            if (achievement == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, achievement.UserId))
            {
                return Forbid();
            }

            Achievements = achievement;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var achievement = await _repoAchievement.GetByIDAsync(id);
            if (achievement == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, achievement.UserId))
            {
                return Forbid();
            }

            Achievements = achievement;
            await _repoAchievement.DeleteEntityAsync(Achievements);
            return RedirectToPage("./Index");
        }
    }
}
