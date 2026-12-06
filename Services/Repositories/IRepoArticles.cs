namespace liaqatiV10.Services.Repositories
{
    public class IRepoArticles
    {
        private readonly LiaqatiDBContext _context;
        private readonly IHttpContextAccessor _HttpContextAccessor;
        private readonly IRepoFavorite _IRepoFavorite;

        public IRepoArticles(LiaqatiDBContext context, IHttpContextAccessor httpContextAccessor, IRepoFavorite iRepoFavorite)
        {
            _context = context;
            _HttpContextAccessor = httpContextAccessor;
            _IRepoFavorite = iRepoFavorite;
        }

        public async Task<Article> AddEntityAsync(Article Entity)
        {
            await _context.TblArticles.AddAsync(Entity);
            await SaveAsync();
            return Entity;
        }

        public async Task<Article> DeleteEntityAsync(Article Entity)
        {
            if (Entity != null)
            {
                _context.TblArticles.Remove(Entity);
                await SaveAsync();
                return Entity;
            }
            else
            {
                return new Article();
            }
        }

        public async Task<Article> DeleteEntityAsync(string Id)
        {
            var article = await _context.TblArticles.FindAsync(Id);
            if (article != null)
            {
                _context.TblArticles.Remove(article);
                await SaveAsync();
                return article;
            }
            else
            {
                return new Article();
            }
        }

        public async Task<IEnumerable<Article>> GetAllAsync()
        {
            return await _context.TblArticles.Include(art => art.Category).ToListAsync();
        }

        // قراءة خفيفة: عدد محدود من السجلات مع التصنيف بدون تتبع — للعرض في الواجهات العامة
        public async Task<List<Article>> GetTopAsync(int count)
        {
            return await _context.TblArticles
                .AsNoTracking()
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Article?> GetByIDAsync(string EntityId)
        {
            return await _context.TblArticles
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == EntityId);
        }

        public async Task SaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }

        public async Task<Article> UpdateEntityAsync(Article Entity)
        {
            Article? article = await _context.TblArticles.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (article != null)
            {
                _context.TblArticles.Update(Entity);
                await SaveAsync();
                return Entity;

            }
            else
            {
                return new Article();
            }
        }

        public async Task<QueryPageResult<VmArticles>> SearchArticles(ArticlesQueryParamters artParameters)
        {
            IQueryable<VmArticles> articles = (await GetAllAsync()).Select(art => new VmArticles()
            {
                avgReading = art.avgReading,
                CategoryId = art.CategoryId,
                CategoryName = art.Category?.Name,
                Description = art.Description,
                Id = art.Id,
                Image = art.Image,
                IsFavorite = 0,
                LikesNumber = art.LikesNumber,
                CreatedDate = art.CreatedDate,
                Title = art.Title,
                UserId = art.UserId,
                ViewsNumber = art.ViewsNumber
            }).AsQueryable();

            if (_HttpContextAccessor.HttpContext is not null)
            {
                var user = _HttpContextAccessor.HttpContext.User;
                var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
                List<VmArticles> articleList = articles.ToList();

                if (user?.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(userId))
                {
                    foreach (var item in articleList)
                    {
                        item.IsFavorite = 0;
                    }
                }
                else
                {
                    List<Favorite>? list = await _IRepoFavorite.GetByUserIDAsync(userId);
                    List<string?>? favArticleIds = list?.Where(p => p.Type == "مقالات").Select(s => s.ArticleId).ToList();
                    if (favArticleIds is not null)
                    {
                        foreach (var item in articleList)
                        {
                            item.IsFavorite = favArticleIds.Contains(item.Id) ? 2 : 1;
                        }
                    }
                }

                articles = articleList.AsQueryable();
            }
            List<AppliedFilters> ListOfSelectedFilters = new();

            if (!string.IsNullOrEmpty(artParameters.UserId))
            {
                artParameters.CurPage = 1;

                articles = articles.Where(p => p.UserId == artParameters.UserId);
            }
            if (!string.IsNullOrEmpty(artParameters.SearchTearm))
            {
                artParameters.CurPage = 1;

                articles = articles.Where(art => art.Title != null && art.Title.ToLower().Trim().Contains(artParameters.SearchTearm.Trim().ToLower()));
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(artParameters.SearchTearm), propartyValue: artParameters.SearchTearm));

            }
            if (!string.IsNullOrEmpty(artParameters.Title))
            {
                artParameters.CurPage = 1;
                articles = articles.Where(art => art.Title != null && art.Title.ToLower().Trim().Contains(artParameters.Title.Trim().ToLower()));
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(artParameters.Title), propartyValue: artParameters.Title));
            }

            if (!string.IsNullOrEmpty(artParameters.SortBy))
            {
                bool isDesc = string.Equals(artParameters.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                if (artParameters.SortBy.Equals(nameof(Article.Title), StringComparison.OrdinalIgnoreCase))
                {
                    articles = isDesc ? articles.OrderByDescending(p => p.Title) : articles.OrderBy(p => p.Title);
                }
                else if (artParameters.SortBy.Equals(nameof(Article.LikesNumber), StringComparison.OrdinalIgnoreCase))
                {
                    articles = isDesc ? articles.OrderByDescending(p => p.LikesNumber) : articles.OrderBy(p => p.LikesNumber);
                }
                else if (artParameters.SortBy.Equals(nameof(Article.CreatedDate), StringComparison.OrdinalIgnoreCase))
                {
                    articles = isDesc ? articles.OrderByDescending(p => p.CreatedDate) : articles.OrderBy(p => p.CreatedDate);
                }
                else if (artParameters.SortBy.Equals(nameof(Article.avgReading), StringComparison.OrdinalIgnoreCase))
                {
                    articles = isDesc ? articles.OrderByDescending(p => p.avgReading) : articles.OrderBy(p => p.avgReading);
                }
                else if (artParameters.SortBy.Equals(nameof(Article.ViewsNumber), StringComparison.OrdinalIgnoreCase))
                {
                    articles = isDesc ? articles.OrderByDescending(p => p.ViewsNumber) : articles.OrderBy(p => p.ViewsNumber);
                }
            }
            QueryPageResult<VmArticles> qpResult = CommonMethods.GetPageResult(articles, artParameters);
            qpResult.ListOfSelectedFilters = ListOfSelectedFilters;
            return qpResult;
        }
    }
}
