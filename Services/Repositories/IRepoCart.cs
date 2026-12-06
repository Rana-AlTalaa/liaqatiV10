namespace liaqatiV10.Services.Repositories
{
    public class IRepoCart : IDisposable
    {
        private readonly LiaqatiDBContext _db;
        private readonly UserManager<User> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IRepoCart(LiaqatiDBContext db, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<int> AddToCart(string id)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(id))
            {
                return 0;
            }

            var service = await _db.TblServices.FirstOrDefaultAsync(p => p.Id == id);
            if (service is null)
            {
                return await GetCartItemCount(userId);
            }

            var cartItem = await _db.TblCartItem.FirstOrDefaultAsync(c => c.UserId == userId && c.ServiceId == id);
            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    Id = Guid.NewGuid().ToString(),
                    ServiceId = id,
                    UserId = userId,
                    Service = service,
                    Quantity = 1,
                    DateCreated = DateTime.Now,
                    UnitPrice = service.Price ?? 0
                };
                _db.TblCartItem.Add(cartItem);
            }
            else
            {
                cartItem.Quantity++;
            }

            await _db.SaveChangesAsync();
            return await GetCartItemCount(userId);
        }

        public async Task<int> RemoveItem(string ServiceId)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return 0;
            }

            var cartItem = await _db.TblCartItem
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ServiceId == ServiceId);
            if (cartItem is not null)
            {
                if (cartItem.Quantity <= 1)
                    _db.TblCartItem.Remove(cartItem);
                else
                    cartItem.Quantity--;

                await _db.SaveChangesAsync();
            }

            return await GetCartItemCount(userId);
        }

        public async Task<int> RemoveItemFromCart(string ServiceId)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return 0;
            }

            var cartItem = await _db.TblCartItem
                .FirstOrDefaultAsync(a => a.UserId == userId && a.ServiceId == ServiceId);
            if (cartItem is not null)
            {
                _db.TblCartItem.Remove(cartItem);
                await _db.SaveChangesAsync();
            }

            return await GetCartItemCount(userId);
        }

        public async Task<int> GetCartItemCount(string userId = "")
        {
            if (string.IsNullOrEmpty(userId))
            {
                userId = GetUserId() ?? string.Empty;
            }
            if (string.IsNullOrEmpty(userId))
            {
                return 0;
            }

            return await _db.TblCartItem.CountAsync(c => c.UserId == userId);
        }

        public async Task<int> RemoveAllItem(List<CartItem> list)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId) || list is null || list.Count == 0)
            {
                return await GetCartItemCount(userId ?? string.Empty);
            }

            var itemsToRemove = list.Where(c => c.UserId == userId).ToList();
            if (itemsToRemove.Count > 0)
            {
                _db.TblCartItem.RemoveRange(itemsToRemove);
                await _db.SaveChangesAsync();
            }

            return await GetCartItemCount(userId);
        }

        public void Dispose()
        {
            _db?.Dispose();
        }

        public async Task<List<CartItem>> GetCartItems()
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return new List<CartItem>();
            }

            return await _db.TblCartItem
                .Include(c => c.Service!)
                .ThenInclude(s => s.Files)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        private string? GetUserId()
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            if (principal is null)
            {
                return null;
            }
            return _userManager.GetUserId(principal);
        }
    }
}
