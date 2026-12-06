using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FavoritesApiController : ControllerBase
    {
        private readonly IRepoFavorite _repoFavorite;

        public FavoritesApiController(IRepoFavorite repoFavorite)
        {
            _repoFavorite = repoFavorite;
        }

        [HttpGet("AddFavorites/{id}")]
        public async Task<ActionResult<string>> AddFavorites(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId) || string.IsNullOrWhiteSpace(id))
            {
                return Unauthorized();
            }

            string state = await _repoFavorite.ToggleUserFavoriteAsync(
                userId,
                id,
                "منتجات",
                f => f.ServicesId == id || f.ExerciseId == id || f.HealthyRecipeId == id || f.ArticleId == id,
                f => f.ServicesId = id);

            return Ok(state);
        }
    }
}