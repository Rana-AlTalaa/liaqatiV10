namespace liaqatiV10.Services.Repositories
{
    public class IRepoTraking
    {
        private readonly LiaqatiDBContext _context;

        public IRepoTraking(LiaqatiDBContext context)
        {
            _context = context;
        }

        public async Task<Tracking> AddEntityAsync(Tracking Entity)
        {
            await _context.TblTracking.AddAsync(Entity);
            await SaveAsync();
            return Entity;
        }

        public async Task<Tracking> DeleteEntityAsync(Tracking Entity)
        {
            if (Entity != null)
            {
                _context.TblTracking.Remove(Entity);
                await SaveAsync();
                return Entity;
            }
            else
            {
                return new Tracking();
            }
        }

        public async Task<Tracking> DeleteEntityAsync(string Id)
        {
            var rate = await _context.TblTracking.FindAsync(Id);
            if (rate != null)
            {
                _context.TblTracking.Remove(rate);
                await SaveAsync();
                return rate;
            }
            else
            {
                return new Tracking();
            }
        }

        public async Task<IEnumerable<Tracking>> GetAllAsync()
        {
            return await _context.TblTracking
                .Include(t => t.Order_Details)
                    .ThenInclude(od => od!.Order)
                .ToListAsync();
        }

        public async Task<Tracking?> GetByIDAsync(string EntityId)
        {
            return await _context.TblTracking
                .Include(a => a.Order_Details)
                    .ThenInclude(od => od!.Order)
                .FirstOrDefaultAsync(a => a.Id == EntityId);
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

        public async Task<Tracking> UpdateEntityAsync(Tracking Entity)
        {
            Tracking? tracking = await _context.TblTracking.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (tracking == null)
            {
                return new Tracking();
            }

            tracking.Iscomplete = Entity.Iscomplete;
            await SaveAsync();
            return tracking;
        }
    }
}
