namespace liaqatiV10.Services.Repositories
{
    public class IRepoFavorite
    {
        private readonly LiaqatiDBContext _context;

        public IRepoFavorite(LiaqatiDBContext context)
        {
            _context = context;
        }

        public async Task<Favorite> AddEntityAsync(Favorite Entity)
        {
            await _context.TblFavorite.AddAsync(Entity);
            await SaveAsync();
            return Entity;
        }

        public async Task<Favorite> DeleteEntityAsync(Favorite Entity)
        {
            if (Entity != null)
            {
                _context.TblFavorite.Remove(Entity);
                await SaveAsync();
                return Entity;
            }
            else
            {
                return new Favorite();
            }
        }

        public async Task<Favorite> DeleteEntityAsync(string Id)
        {
            var favorite = await _context.TblFavorite.FindAsync(Id);
            if (favorite != null)
            {
                _context.TblFavorite.Remove(favorite);
                await SaveAsync();
                return favorite;
            }
            else
            {
                return new Favorite();
            }
        }

        public async Task<IEnumerable<Favorite>> GetAllAsync()
        {
            //.Include(Category => Category.Category).Include(com => com.comments)
            return await _context.TblFavorite.ToListAsync();
        }

        public async Task<Favorite?> GetByIDAsync(string EntityId)
        {
            return await _context.TblFavorite.FirstOrDefaultAsync(a => a.Id == EntityId);
        }

        public async Task<List<Favorite>?> GetByUserIDAsync(string UserId)
        {
            return await _context.TblFavorite.Where(a => a.UserId == UserId).ToListAsync();
        }

        public async Task<Favorite?> GetByServiesIDAsync(string EntityId)
        {
            return await _context.TblFavorite.FirstOrDefaultAsync(a => a.ServicesId == EntityId);
        }



        private async Task<bool> DeleteMatchingAsync(System.Linq.Expressions.Expression<Func<Favorite, bool>> predicate)
        {
            Favorite? favorite = await _context.TblFavorite.FirstOrDefaultAsync(predicate);
            if (favorite == null)
            {
                return false;
            }

            _context.TblFavorite.Remove(favorite);
            await SaveAsync();
            return true;
        }

        public Task<bool> DeleteByExerIdAsync(string EntityId, string? userId = null)
        {
            if (string.IsNullOrEmpty(EntityId)) return Task.FromResult(false);
            return DeleteMatchingAsync(a => a.ExerciseId == EntityId && (userId == null || a.UserId == userId));
        }

        public Task<bool> DeleteByHealIdAsync(string EntityId, string? userId = null)
        {
            if (string.IsNullOrEmpty(EntityId)) return Task.FromResult(false);
            return DeleteMatchingAsync(a => a.HealthyRecipeId == EntityId && (userId == null || a.UserId == userId));
        }

        public Task<bool> DeleteBySerIdAsync(string EntityId, string? userId = null)
        {
            if (string.IsNullOrEmpty(EntityId)) return Task.FromResult(false);
            return DeleteMatchingAsync(a => a.ServicesId == EntityId && (userId == null || a.UserId == userId));
        }

        public Task<bool> DeleteByArticalIdAsync(string EntityId, string? userId = null)
        {
            if (string.IsNullOrEmpty(EntityId)) return Task.FromResult(false);
            return DeleteMatchingAsync(a => a.ArticleId == EntityId && (userId == null || a.UserId == userId));
        }

        public async Task<bool> DeleteFavoriteAsync(string id, string? userId = null)
        {
            bool deleted = false;
            deleted |= await DeleteBySerIdAsync(id, userId);
            deleted |= await DeleteByExerIdAsync(id, userId);
            deleted |= await DeleteByHealIdAsync(id, userId);
            deleted |= await DeleteByArticalIdAsync(id, userId);
            return deleted;
        }

        public async Task<string> ToggleUserFavoriteAsync(
            string userId,
            string entityId,
            string type,
            System.Linq.Expressions.Expression<Func<Favorite, bool>> matchByEntity,
            Action<Favorite> assignForeignKey)
        {
            var existing = await _context.TblFavorite
                .Where(f => f.UserId == userId)
                .FirstOrDefaultAsync(matchByEntity);

            if (existing != null)
            {
                _context.TblFavorite.Remove(existing);
                await SaveAsync();
                return "false";
            }

            var favorite = new Favorite
            {
                Id = CommonMethods.Id_Guid(),
                UserId = userId,
                Type = type
            };
            assignForeignKey(favorite);
            await _context.TblFavorite.AddAsync(favorite);
            await SaveAsync();
            return "true";
        }




        public async Task SaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Favorite> UpdateEntityAsync(Favorite Entity)
        {
            Favorite? chat = await _context.TblFavorite.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (chat != null)
            {
                _context.TblFavorite.Update(Entity);
                await SaveAsync();
                return Entity;

            }
            else
            {
                return new Favorite();
            }
        }
    }
}
