namespace liaqatiV10.Services.Repositories
{
    public class IRepoComment_Servies
    {
        private readonly LiaqatiDBContext _context;

        public IRepoComment_Servies(LiaqatiDBContext context)
        {
            _context = context;
        }

        public async Task<Comment_Servies> AddEntityAsync(Comment_Servies Entity)
        {
            await _context.TblCommentServies.AddAsync(Entity);
            await SaveAsync();
            return Entity;
        }

        public async Task<Comment_Servies> DeleteEntityAsync(Comment_Servies Entity)
        {
            if (Entity != null)
            {
                _context.TblCommentServies.Remove(Entity);
                await SaveAsync();
                return Entity;
            }
            else
            {
                return new Comment_Servies();
            }
        }

        public async Task<Comment_Servies> DeleteEntityAsync(string Id)
        {
            var commentServies = await _context.TblCommentServies.FindAsync(Id);
            if (commentServies != null)
            {
                _context.TblCommentServies.Remove(commentServies);
                await SaveAsync();
                return commentServies;
            }
            else
            {
                return new Comment_Servies();
            }
        }

        public async Task<IEnumerable<Comment_Servies>> GetAllAsync()
        {
            //.Include(Category => Category.Category).Include(com => com.comments)
            return await _context.TblCommentServies.ToListAsync();
        }

        public async Task<List<Comment_Servies>> GetByServiceAsync(string serviceId)
        {
            return await _context.TblCommentServies
                .Where(c => c.ServicesId == serviceId)
                .OrderByDescending(c => c.Date)
                .ToListAsync();
        }

        /// <summary>
        /// يضيف تقييمًا جديدًا ثم يعيد حساب متوسط التقييم للخدمة (نجوم 1-5 تُخزَّن كنسبة 0-100)
        /// </summary>
        public async Task<Comment_Servies> AddCommentAndRecalcRateAsync(Comment_Servies Entity)
        {
            await _context.TblCommentServies.AddAsync(Entity);

            if (!string.IsNullOrEmpty(Entity.ServicesId))
            {
                var service = await _context.TblServices.FirstOrDefaultAsync(s => s.Id == Entity.ServicesId);
                if (service != null)
                {
                    var rates = await _context.TblCommentServies
                        .Where(c => c.ServicesId == Entity.ServicesId && c.RatePercentage != null)
                        .Select(c => c.RatePercentage!.Value)
                        .ToListAsync();
                    // التقييم الجديد لم يُحفظ بعد لذا نضمّنه يدويًا في المتوسط
                    if (Entity.RatePercentage != null)
                    {
                        rates.Add(Entity.RatePercentage.Value);
                    }
                    if (rates.Count > 0)
                    {
                        service.RatePercentage = Math.Round(rates.Average(), 1);
                    }
                }
            }

            await SaveAsync();
            return Entity;
        }

        /// <summary>
        /// يتحقق من هوية المستخدم والبيانات ثم يضيف تعليق وتقييم الخدمة ويعيد حساب المتوسط
        /// </summary>
        public async Task<(bool Succeeded, bool Unauthenticated, string? ErrorMessage)> AddUserCommentAsync(
            System.Security.Claims.ClaimsPrincipal principal,
            UserManager<User> userManager,
            string? serviceId,
            string? commentText,
            int stars,
            string commentFor)
        {
            if (principal.Identity?.IsAuthenticated != true)
            {
                return (false, true, null);
            }

            var user = await userManager.GetUserAsync(principal);
            if (user == null || string.IsNullOrEmpty(serviceId))
            {
                return (false, true, null);
            }

            if (string.IsNullOrWhiteSpace(commentText) || stars < 1 || stars > 5)
            {
                return (false, false, "اكتب تعليقك واختر تقييمًا من نجمة إلى خمس نجوم.");
            }

            var comment = new Comment_Servies
            {
                Id = Guid.NewGuid().ToString(),
                Date = DateTime.Now,
                Comment = commentText.Trim(),
                commentFor = commentFor,
                repliedFor = "",
                Image = user.Photo ?? "",
                Name = string.Join(" ", new[] { user.Fname, user.Lname }.Where(s => !string.IsNullOrEmpty(s))),
                RatePercentage = stars * 20,
                ServicesId = serviceId
            };

            await AddCommentAndRecalcRateAsync(comment);
            return (true, false, null);
        }

        public async Task<Comment_Servies?> GetByIDAsync(string EntityId)
        {
            return await _context.TblCommentServies.FirstOrDefaultAsync(a => a.Id == EntityId);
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

        public async Task<Comment_Servies> UpdateEntityAsync(Comment_Servies Entity)
        {
            Comment_Servies? commentServies = await _context.TblCommentServies.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (commentServies != null)
            {
                _context.TblCommentServies.Update(Entity);
                await SaveAsync();
                return Entity;

            }
            else
            {
                return new Comment_Servies();
            }
        }
    }
}
