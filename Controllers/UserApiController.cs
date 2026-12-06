using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class UserApiController : ControllerBase
    {
        private readonly IRepoUser _repoUser;
        private readonly UserManager<User> _userManager;

        public UserApiController(IRepoUser repoUser, UserManager<User> userManager)
        {
            _repoUser = repoUser;
            _userManager = userManager;
        }

        [HttpGet("AllExperts")]
        public async Task<IEnumerable<ExpertsViewModel>> GetAllTrainerAsync()
        {
            // إرجاع الحقول العامة فقط (بدون البريد أو رقم الجوال أو PasswordHash أو SecurityStamp)
            return (await _userManager.GetUsersForClaimAsync(new System.Security.Claims.Claim(Database.Expert, "true")))
                .Where(u => u.Active != false)
                .Select(user => new ExpertsViewModel
                {
                    Id = user.Id,
                    FullName = string.Concat(user.Fname, " ", user.Lname).Trim(),
                    Photo = user.Photo,
                    Specialization = user.Specialization,
                    Instagram = user.Instagram,
                    Twitter = user.Twitter,
                    WhatsApp = user.WhatsApp
                });
        }

        [HttpPost]
        [Route("searchforExperts")]
        public async Task<ActionResult> SearchForExperts([FromBody] ExpertQueryParamters exqParameters)
        {
            return Ok(await _repoUser.SearchExperts(exqParameters));
        }
    }
}