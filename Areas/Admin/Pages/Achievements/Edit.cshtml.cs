using liaqatiV10.Services;

namespace liaqatiV10.Areas.Admin.Pages.Achievements
{
    public class EditModel : PageModel
    {
        private readonly IRepoAchievement _repoAchievement;

        public EditModel(IRepoAchievement repoAchievement)
        {
            _repoAchievement = repoAchievement;
        }

        [BindProperty]
        public Achievement Achievements { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || _repoAchievement == null)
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

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Achievements?.Id))
            {
                return NotFound();
            }

            var existing = await _repoAchievement.GetByIDAsync(Achievements.Id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, existing.UserId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            existing.Title = Achievements.Title;
            existing.FromDate = Achievements.FromDate;
            existing.ToDate = Achievements.ToDate;
            existing.File = Achievements.File;

            await _repoAchievement.UpdateEntityAsync(existing);
            return RedirectToPage("./Index");
        }
    }
}
