namespace liaqatiV10.Services.Repositories
{
    public class IRepoMealPlans
    {
        private readonly LiaqatiDBContext _context;
        readonly IRepoFavorite _IRepoFavorite;
        readonly IHttpContextAccessor _HttpContextAccessor;
        public IRepoMealPlans(LiaqatiDBContext context, IRepoFavorite iRepoFavorite, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _IRepoFavorite = iRepoFavorite;
            _HttpContextAccessor = httpContextAccessor;
        }

        public async Task<MealPlans> AddEntityAsync(MealPlans Entity)
        {
            await _context.TblMealPlans.AddAsync(Entity);
            await SaveAsync();
            return Entity;
        }

        public async Task<MealPlans> DeleteEntityAsync(MealPlans Entity)
        {
            if (Entity != null)
            {
                _context.TblMealPlans.Remove(Entity);
                await SaveAsync();
                return Entity;
            }
            else
            {
                return new MealPlans();
            }
        }

        public async Task<MealPlans> DeleteEntityAsync(string Id)
        {
            var MealPlans = await _context.TblMealPlans.FindAsync(Id);
            if (MealPlans != null)
            {
                _context.TblMealPlans.Remove(MealPlans);
                await SaveAsync();
                return MealPlans;
            }
            else
            {
                return new MealPlans();
            }
        }

        public async Task<IEnumerable<MealPlans>> GetAllAsync()
        {
            return await _context.TblMealPlans
                .Include(m => m.Services!).ThenInclude(s => s.Category)
                .Include(m => m.Services!).ThenInclude(s => s.Files)
                .ToListAsync();
        }

        public async Task<MealPlans?> GetByIDAsync(string EntityId)
        {
            return await _context.TblMealPlans
                .Include(m => m.Services!).ThenInclude(s => s.Category)
                .Include(m => m.Services!).ThenInclude(s => s.User)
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
        public List<Meal_Healthy> GetMultiMeal_Healthy(string id, int week, int day)
        {
            return _context.TblMeal_Healthy
                .Include(p => p.HealthyRecipe)
                .Where(program => program.MealPlansId == id && program.Day == day && program.Week == week)
                .ToList();
        }
        
        public async Task<QueryPageResult<MealPlanVM>> SearchMealPlan(MealPlansQueryParamters Parameters)
        {
            IQueryable<MealPlanVM> MealPlans = (await GetAllAsync()).Select(p =>
               new MealPlanVM()
               {
                   CategoryName = p.Services?.Category?.Name,
                   Id = p.Id,
                   UserId = p.Services?.UserId,
                   Images = p.Services?.Files?.Select(p => p.Path)?.ToList(),
                   Image = p.Image,
                   CategoryId = p.Services?.CategoryId,
                   RatePercentage = p.Services?.RatePercentage,
                   Length = p.Length,
                   DietaryType = p.DietaryType,
                   MealType = p.MealType,
                   Price = p.Services?.Price,
                   Title = p.Services?.Title,
                   IsFavorite = 0,
                   shortDescription = p.Services?.ShortDescription,
               }).AsQueryable();
            List<AppliedFilters>? ListOfSelectedFilters = new();

            List<Favorite>? list = new();
            List<MealPlanVM>? MealPlans2 = new();
            List<string?>? list2 = new();
            if (_HttpContextAccessor.HttpContext is not null)
            {
                var user = _HttpContextAccessor.HttpContext.User;
                var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
                MealPlans2 = MealPlans.ToList();

                if (user?.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(userId))
                {
                    foreach (var item in MealPlans2)
                    {
                        item.IsFavorite = 0;
                    }
                }
                else
                {
                    list = await _IRepoFavorite.GetByUserIDAsync(userId);
                    if (list is not null)
                    {
                        list2 = list.Where(p => p.Type == "نظام غذائي").Select(s => s.ServicesId).ToList();
                    }
                    foreach (var item in MealPlans2)
                    {
                        item.IsFavorite = list2.Contains(item.Id) ? 2 : 1;
                    }
                }
                MealPlans = MealPlans2.AsQueryable();
            }

            if (!string.IsNullOrEmpty(Parameters.UserId))
            {
                MealPlans = MealPlans.Where(p => p.UserId == Parameters.UserId);
            }
            if (!string.IsNullOrEmpty(Parameters.CategoryId))
            {

                MealPlans = MealPlans.Where(p => p.CategoryId == Parameters.CategoryId);
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.CategoryId), Parameters.CategoryId.ToString() ?? ""));

            }
            string str = "";
            if (Parameters.MinPrice != null)
            {

                MealPlans = MealPlans.Where(p => p.Price >= Parameters.MinPrice);
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.MinPrice), Parameters.MinPrice.ToString() ?? ""));

            }
            str += Parameters.MinPrice == null ? "Min" : Parameters.MinPrice.ToString();
            str += "-";

            if (Parameters.MaxPrice != null)
            {


                MealPlans = MealPlans.Where(p => p.Price <= Parameters.MaxPrice);
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.MaxPrice), Parameters.MaxPrice.ToString() ?? ""));

            }
            str += Parameters.MaxPrice == null ? "Max" : Parameters.MaxPrice.ToString();
            if ((Parameters.MaxPrice != null && Parameters.MinPrice != null)
                || Parameters.MinPrice != null || Parameters.MaxPrice != null)
            {
                ListOfSelectedFilters.Add(new AppliedFilters("Price", str));
            }
            if (!string.IsNullOrEmpty(Parameters.SearchTearm))
            {

                MealPlans = MealPlans.Where(p => p.Title != null && p.Title.ToLower().Contains(Parameters.SearchTearm.ToLower()));

                ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.SearchTearm), Parameters.SearchTearm.ToString() ?? ""));
            }
            if (!string.IsNullOrEmpty(Parameters.Title))
            {
                MealPlans = MealPlans.Where(p => p.Title != null && p.Title.ToLower().Contains(Parameters.Title.ToLower()));
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.Title), Parameters.Title.ToString() ?? ""));

            }
            if (Parameters.DietaryType is not null && Parameters.DietaryType.Count != 0)
            {
                List<MealPlanVM> MealPlan = new();
                foreach (var item in Parameters.DietaryType.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    MealPlan.AddRange(MealPlans.Where(p => p.DietaryType != null && p.DietaryType.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.DietaryType), item));
                }
                MealPlans = MealPlan.DistinctBy(p => p.Id).AsQueryable();
            }

            if (Parameters.MealType is not null && Parameters.MealType.Count != 0)
            {
                List<MealPlanVM> MealPlan = new();
                foreach (var item in Parameters.MealType.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    MealPlan.AddRange(MealPlans.Where(p => p.MealType != null && p.MealType.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.MealType), item));
                }
                MealPlans = MealPlan.DistinctBy(p => p.Id).AsQueryable();
            }

            if (Parameters.Length is not null && Parameters.Length.Count != 0)
            {
                List<MealPlanVM> MealPlan = new();
                foreach (var item in Parameters.Length.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    MealPlan.AddRange(MealPlans.Where(p => p.Length != null && p.Length.ToString()!.ToLower().Trim() == term));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(Parameters.Length), item));
                }
                MealPlans = MealPlan.DistinctBy(p => p.Id).AsQueryable();
            }

            if (!string.IsNullOrEmpty(Parameters.SortBy))
            {
                bool isDesc = string.Equals(Parameters.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                if (Parameters.SortBy.Equals(nameof(Service.Title), StringComparison.OrdinalIgnoreCase))
                {
                    MealPlans = isDesc ? MealPlans.OrderByDescending(p => p.Title) : MealPlans.OrderBy(p => p.Title);
                }
                else if (Parameters.SortBy.Equals(nameof(Service.Price), StringComparison.OrdinalIgnoreCase))
                {
                    MealPlans = isDesc ? MealPlans.OrderByDescending(p => p.Price) : MealPlans.OrderBy(p => p.Price);
                }
                else if (Parameters.SortBy.Equals(nameof(Models.MealPlans.MealType), StringComparison.OrdinalIgnoreCase))
                {
                    MealPlans = isDesc ? MealPlans.OrderByDescending(p => p.MealType) : MealPlans.OrderBy(p => p.MealType);
                }
                else if (Parameters.SortBy.Equals(nameof(Models.MealPlans.DietaryType), StringComparison.OrdinalIgnoreCase))
                {
                    MealPlans = isDesc ? MealPlans.OrderByDescending(p => p.DietaryType) : MealPlans.OrderBy(p => p.DietaryType);
                }
                else if (Parameters.SortBy.Equals(nameof(Service.RatePercentage), StringComparison.OrdinalIgnoreCase))
                {
                    MealPlans = isDesc ? MealPlans.OrderByDescending(p => p.RatePercentage) : MealPlans.OrderBy(p => p.RatePercentage);
                }
            }

            List<int> MealTypeCounters = new();
            List<string> MealType = Database.GetListOfMealType().Select(b => b.Value).ToList();
            foreach (var item in MealType)
            {
                if (item is not null)
                {
                    MealTypeCounters.Add(MealPlans.Count(ex => ex.MealType != null && ex.MealType.ToLower().Trim().Contains(item.ToLower().Trim())));
                }

            }
            List<int> DietaryTypeCounters = new();
            List<string> DietaryType = Database.GetListOfDietaryType().Select(b => b.Value).ToList();
            foreach (var item in DietaryType)
            {
                if (item is not null)
                {
                    DietaryTypeCounters.Add(MealPlans.Count(ex => ex.DietaryType != null && ex.DietaryType.ToString()!.ToLower().Trim().Contains(item.ToLower().Trim())));

                }
            }
            List<int> ProgramLengthCounters = new();
            List<string> ProgramLength = Database.GetListOfMealPlanLength().Select(b => b.Value).ToList();
            foreach (var item in ProgramLength)
            {
                if (item is not null)
                {
                    ProgramLengthCounters.Add(MealPlans.Count(ex => ex.Length != null && ex.Length.ToString()!.ToLower().Trim() == item.ToLower().Trim()));

                }
            }
            QueryPageResult<MealPlanVM> queryPageResult = CommonMethods.GetPageResult(MealPlans, Parameters);
            MealPlanQueryPageResult mealPlanQueryPageResult = new()
            {
                DietaryTypeCounters = DietaryTypeCounters,
                MealTypeCounters = MealTypeCounters,
                ProgramLengthCounters = ProgramLengthCounters,
                ListOfData = queryPageResult.ListOfData,
                NextPage = queryPageResult.NextPage,
                TotalCount = queryPageResult.TotalCount,
                TotalPages = queryPageResult.TotalPages,
                PreviousPage = queryPageResult.PreviousPage,
                LastRowOnPage = queryPageResult.LastRowOnPage,
                FirstRowOnPage = queryPageResult.FirstRowOnPage,
                ListOfSelectedFilters = ListOfSelectedFilters
            };
            return mealPlanQueryPageResult;

        }


        public async Task<List<MealPlans>> GetbyUserId(string id)
        {
            return await _context.TblMealPlans
                .Include(p => p.Services!)
                .ThenInclude(s => s.Category)
                .Where(p => p.Services != null && p.Services.UserId == id)
                .ToListAsync();
        }

        public async Task<MealPlans> UpdateEntityAsync(MealPlans Entity)
        {
            MealPlans? MealPlans = await _context.TblMealPlans.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (MealPlans != null)
            {
                _context.TblMealPlans.Update(Entity);
                await SaveAsync();
                return Entity;

            }
            else
            {
                return new MealPlans();
            }
        }
    }
}
