using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace liaqatiV10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartApiController : ControllerBase
    {
        private readonly IRepoCart _repoCart;

        public CartApiController(IRepoCart repoCart)
        {
            _repoCart = repoCart;
        }

        [HttpGet("AddToCart/{id}")]
        public async Task<ActionResult<int>> AddToCart(string id)
        {
            return Ok(await _repoCart.AddToCart(id));
        }

        [HttpGet("CountCart")]
        public async Task<ActionResult<int>> CountCart()
        {
            int count = await _repoCart.GetCartItemCount();
            return Ok(count);
        }
    }
}