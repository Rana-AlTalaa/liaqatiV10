using Microsoft.AspNetCore.Mvc;

namespace liaqatiV10.Components
{
    public class TrainersViewComponent : ViewComponent
    {
        private readonly UserManager<User> _userManager;
        public TrainersViewComponent(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listOfUsers = (await _userManager.GetUsersInRoleAsync("Expert")).Except(await _userManager.GetUsersInRoleAsync("Admin"));
            return View((listOfUsers).ToList());
        }

    }
}
