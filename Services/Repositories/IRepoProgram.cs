namespace liaqatiV10.Services.Repositories
{
    public class IRepoProgram
    {
        private readonly LiaqatiDBContext _context; private readonly IRepoFavorite _IRepoFavorite;

        private readonly IHttpContextAccessor _HttpContextAccessor;
        private readonly IRepoOrder_Details _repoOrder;

        public IRepoProgram(LiaqatiDBContext context, IHttpContextAccessor httpContextAccessor, IRepoFavorite IRepoFavorite, IRepoOrder_Details repoOrder)
        {
            _context = context;
            _HttpContextAccessor = httpContextAccessor;
            _IRepoFavorite = IRepoFavorite;
            _repoOrder = repoOrder;
        }
        public async Task<bool> AddProgram(SportsProgram SportsProgram)
        {
            await _context.TblSportsProgram.AddAsync(SportsProgram);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteProgram(string? id)
        {
            List<SportsProgram> SportsProgram = _context.TblSportsProgram.Include(x => x.Services).Include(p => p.Exercies_Programs).ToList();
            SportsProgram? sport = SportsProgram.FirstOrDefault(p => p.Id==id);
            if (sport == null) { return false; }
            _context.TblSportsProgram.Remove(sport);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SportsProgram>> GetAllProgram()
        {
            // إضافة Services حتى تظبط عناوين البرامج وبطاقات الفيديو والمفضلة والسلة
            return await _context.TblSportsProgram.Include(p => p.Services).Include(p => p.Exercies_Programs).ToListAsync();
        }
        public async Task<SportsProgram?> GetProgram(string? id)
        {
            return await _context.TblSportsProgram
                .Include(p => p.Services!)
                .Include(p => p.Exercies_Programs)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> UpdateProgram(SportsProgram SportsProgram)
        {
            _context.TblSportsProgram.Update(SportsProgram);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<SportsProgram>> GetbyUserId(string id)
        {
            return await _context.TblSportsProgram
                .Include(p => p.Services!)
                .ThenInclude(s => s.Category)
                .Where(p => p.Services != null && p.Services.UserId == id)
                .ToListAsync();
        }

        public async Task<QueryPageResult<SportProgramVM>> SearchSportsProgram(SportProgramQueryParamters sportProgramQueryParams)
        {

            List<AppliedFilters>? ListOfSelectedFilters = new();
            List<SportProgramVM> program2 = new();
            IQueryable<SportProgramVM> ListOfSportsProgram = (await GetAllProgram()).Select(p =>
              new SportProgramVM()
              {
                  Id = p.Id,
                  UserId = p.Services?.UserId,
                  Image = p.Image ?? "",
                  Price = p.Services?.Price,
                  Title = p.Services?.Title,
                  BodyFocus = p.BodyFocus,
                  ShortDescription = p.Services?.ShortDescription ?? "",
                  Difficulty = p.Difficulty,
                  Duration = p.Duration,
                  CategoryId = p.Services?.CategoryId,
                  Equipment = p.Equipment,
                  Length = p.Length,
                  TrainingType = p.TrainingType,
                  CategoryName = p.Services?.Category?.Name,
                  Description = p.Services?.Description,
                  RatePercentage = p.Services?.RatePercentage,
                  IsFavorite = 0,
                  IsPay=0
              }).AsQueryable();
            if (_HttpContextAccessor.HttpContext is not null)
            {
                List<Favorite>? list = new();
                List<string?>? list2 = new();
                var user = _HttpContextAccessor.HttpContext.User;
                var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
                program2 = ListOfSportsProgram.ToList();

                if (user?.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(userId))
                {
                    foreach (var item in program2)
                    {
                        item.IsFavorite = 0;
                    }
                }
                else
                {
                    list = await _IRepoFavorite.GetByUserIDAsync(userId);
                    list2 = list?.Where(p => p.Type == "نظام رياضي").Select(s => s.ServicesId).ToList();

                    var paidServiceIds = (await _repoOrder.GetAllAsync())
                        .Where(p => p.Order?.UserId == userId && p.ServiceId != null)
                        .Select(p => p.ServiceId!)
                        .ToHashSet();

                    foreach (var items in program2)
                    {
                        items.IsPay = items.Id != null && paidServiceIds.Contains(items.Id) ? 1 : 0;
                    }

                    if (list2 is not null)
                    {
                        foreach (var item in program2)
                        {
                            item.IsFavorite = list2.Contains(item.Id) ? 2 : 1;
                        }
                    }
                }

                ListOfSportsProgram = program2.AsQueryable();
            }

            if (!string.IsNullOrEmpty(sportProgramQueryParams.UserId))
            {

                ListOfSportsProgram = ListOfSportsProgram.Where(p => p.UserId == sportProgramQueryParams.UserId);
            }
            if (!string.IsNullOrEmpty(sportProgramQueryParams.SearchTearm))
            {


                ListOfSportsProgram = ListOfSportsProgram.Where(p =>
               (p.Title != null && p.Title.ToLower().Trim().Contains(sportProgramQueryParams.SearchTearm.ToLower().Trim())) ||
                  (p.ShortDescription != null && p.ShortDescription.ToLower().Trim().Contains(sportProgramQueryParams.SearchTearm.ToLower().Trim())) ||
                       (p.Description != null && p.Description.ToLower().Trim().Contains(sportProgramQueryParams.SearchTearm.ToLower().Trim())
               ));
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.SearchTearm), sportProgramQueryParams.SearchTearm ?? ""));
            }
            if (sportProgramQueryParams.Length is not null && sportProgramQueryParams.Length.Count != 0)
            {
                List<SportProgramVM> ListOfSportsPrograms = new();
                foreach (var item in sportProgramQueryParams.Length)
                {
                    if (item != null)
                    {
                        var term = item.ToLower().Trim();
                        ListOfSportsPrograms.AddRange(ListOfSportsProgram.Where(p => p.Length != null && p.Length.ToString()!.ToLower().Trim().Contains(term)));
                        ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.Length), item));
                    }
                }
                ListOfSportsProgram = ListOfSportsPrograms.DistinctBy(p => p.Id).AsQueryable();
            }
            if (!string.IsNullOrEmpty(sportProgramQueryParams.Title))
            {


                ListOfSportsProgram = ListOfSportsProgram.Where(p => p.Title != null && p.Title.ToLower().Trim() == sportProgramQueryParams.Title.ToLower().Trim());
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.Title), sportProgramQueryParams.Title.ToString() ?? ""));

            }
            string str = "";
            if (sportProgramQueryParams.MinDuration != null)
            {

                ListOfSportsProgram = ListOfSportsProgram.Where(p => p.Duration >= sportProgramQueryParams.MinDuration);

            }
            str += sportProgramQueryParams.MinDuration == null ? "Min" : sportProgramQueryParams.MinDuration.ToString();
            str += "-";
            if (sportProgramQueryParams.MaxDuration != null)
            {


                ListOfSportsProgram = ListOfSportsProgram.Where(p => p.Duration <= sportProgramQueryParams.MaxDuration);
            }
            str += sportProgramQueryParams.MaxDuration == null ? "Max" : sportProgramQueryParams.MaxDuration.ToString();
            if ((sportProgramQueryParams.MaxDuration != null && sportProgramQueryParams.MinDuration != null)
                || sportProgramQueryParams.MinDuration != null || sportProgramQueryParams.MaxDuration != null)
            {
                ListOfSelectedFilters.Add(new AppliedFilters("Duration", str));
            }
            str = "";
            if (sportProgramQueryParams.MinPrice != null)
            {

                ListOfSportsProgram = ListOfSportsProgram.Where(p => p.Price >= sportProgramQueryParams.MinPrice);

            }
            str += sportProgramQueryParams.MinPrice == null ? "Min" : sportProgramQueryParams.MinPrice.ToString();
            str += "-";
            if (sportProgramQueryParams.MaxPrice != null)
            {

                ListOfSportsProgram = ListOfSportsProgram.Where(p => p.Price <= sportProgramQueryParams.MaxPrice);
            }
            str += sportProgramQueryParams.MaxPrice == null ? "Max" : sportProgramQueryParams.MaxPrice.ToString();
            if ((sportProgramQueryParams.MaxPrice != null && sportProgramQueryParams.MinPrice != null)
                || sportProgramQueryParams.MinPrice != null || sportProgramQueryParams.MaxPrice != null)
            {
                ListOfSelectedFilters.Add(new AppliedFilters("Price", propartyValue: str));
            }


            if (sportProgramQueryParams.BodyFocus is not null && sportProgramQueryParams.BodyFocus.Count != 0)
            {
                List<SportProgramVM> ListOfSportsPrograms = new();
                foreach (var item in sportProgramQueryParams.BodyFocus.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    ListOfSportsPrograms.AddRange(ListOfSportsProgram.Where(p => p.BodyFocus != null && p.BodyFocus.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.BodyFocus), item));
                }
                ListOfSportsProgram = ListOfSportsPrograms.DistinctBy(p => p.Id).AsQueryable();
            }
            if (sportProgramQueryParams.TraningType is not null && sportProgramQueryParams.TraningType.Count != 0)
            {
                List<SportProgramVM> ListOfSportsPrograms = new();
                foreach (var item in sportProgramQueryParams.TraningType.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    ListOfSportsPrograms.AddRange(ListOfSportsProgram.Where(p => p.TrainingType != null && p.TrainingType.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.TraningType), item));
                }
                ListOfSportsProgram = ListOfSportsPrograms.DistinctBy(p => p.Id).AsQueryable();
            }
            if (sportProgramQueryParams.Difficulty is not null && sportProgramQueryParams.Difficulty.Count != 0)
            {
                List<SportProgramVM> ListOfSportsPrograms = new();
                foreach (var item in sportProgramQueryParams.Difficulty)
                {
                    var term = item.ToString().ToLower().Trim();
                    ListOfSportsPrograms.AddRange(ListOfSportsProgram.Where(p => p.Difficulty != null && p.Difficulty.ToString()!.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.Difficulty), item.ToString()));
                }
                ListOfSportsProgram = ListOfSportsPrograms.DistinctBy(p => p.Id).AsQueryable();
            }
            if (sportProgramQueryParams.Equipment is not null && sportProgramQueryParams.Equipment.Count != 0)
            {
                List<SportProgramVM> ListOfSportsPrograms = new();
                foreach (var item in sportProgramQueryParams.Equipment.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    ListOfSportsPrograms.AddRange(ListOfSportsProgram.Where(p => p.Equipment != null && p.Equipment.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(sportProgramQueryParams.Equipment), item));
                }
                ListOfSportsProgram = ListOfSportsPrograms.DistinctBy(p => p.Id).AsQueryable();
            }

            if (!string.IsNullOrEmpty(sportProgramQueryParams.SortBy))
            {
                bool isDesc = string.Equals(sportProgramQueryParams.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                if (sportProgramQueryParams.SortBy.Equals(nameof(Service.Title), StringComparison.OrdinalIgnoreCase))
                {
                    ListOfSportsProgram = isDesc
                        ? ListOfSportsProgram.OrderByDescending(p => p.Title)
                        : ListOfSportsProgram.OrderBy(p => p.Title);
                }
                else if (sportProgramQueryParams.SortBy.Equals(nameof(Service.Price), StringComparison.OrdinalIgnoreCase))
                {
                    ListOfSportsProgram = isDesc
                        ? ListOfSportsProgram.OrderByDescending(p => p.Price)
                        : ListOfSportsProgram.OrderBy(p => p.Price);
                }
                else if (sportProgramQueryParams.SortBy.Equals(nameof(Service.RatePercentage), StringComparison.OrdinalIgnoreCase))
                {
                    ListOfSportsProgram = isDesc
                        ? ListOfSportsProgram.OrderByDescending(p => p.RatePercentage)
                        : ListOfSportsProgram.OrderBy(p => p.RatePercentage);
                }
                else if (sportProgramQueryParams.SortBy.Equals(nameof(SportsProgram.Difficulty), StringComparison.OrdinalIgnoreCase))
                {
                    ListOfSportsProgram = isDesc
                        ? ListOfSportsProgram.OrderByDescending(p => p.Difficulty)
                        : ListOfSportsProgram.OrderBy(p => p.Difficulty);
                }
                else if (sportProgramQueryParams.SortBy.Equals(nameof(SportsProgram.Duration), StringComparison.OrdinalIgnoreCase))
                {
                    ListOfSportsProgram = isDesc
                        ? ListOfSportsProgram.OrderByDescending(p => p.Duration)
                        : ListOfSportsProgram.OrderBy(p => p.Duration);
                }
            }

            List<int> BodyfocusCounters = new();
            List<string> bodyfocus = Database.GetListOfBodyFocus().Select(b => b.Value).ToList();
            for (int i = 0; i < bodyfocus.Count; i++)
            {
                var term = bodyfocus[i].ToLower().Trim();
                BodyfocusCounters.Add(ListOfSportsProgram.Count(ex => ex.BodyFocus != null && ex.BodyFocus.ToLower().Trim().Contains(term)));
            }
            List<int> TraningTypeCounters = new();
            List<string> TraningType = Database.GetListOfTrainingType().Select(b => b.Value).ToList();
            for (int i = 0; i < TraningType.Count; i++)
            {
                var term = TraningType[i].ToLower().Trim();
                TraningTypeCounters.Add(ListOfSportsProgram.Count(ex => ex.TrainingType != null && ex.TrainingType.ToLower().Trim().Contains(term)));
            }
            List<int> DifficultyCounters = new();
            List<string> Difficulty = Database.GetListOfDifficulty().Select(b => b.Value).ToList();
            for (int i = 0; i < Difficulty.Count; i++)
            {
                var term = Difficulty[i].ToLower().Trim();
                DifficultyCounters.Add(ListOfSportsProgram.Count(ex => ex.Difficulty != null && ex.Difficulty.ToString()!.ToLower().Trim() == term));
            }
            List<int> EquipmentCounters = new();
            List<string> Equipment = Database.GetListOfEquipment().Select(b => b.Value).ToList();
            for (int i = 0; i < Equipment.Count; i++)
            {
                var term = Equipment[i].ToLower().Trim();
                EquipmentCounters.Add(ListOfSportsProgram.Count(ex => ex.Equipment != null && ex.Equipment.ToLower().Trim().Contains(term)));
            }

            List<int> ProgramCounters = new();
            List<string> programs = Database.GetListOfProgramLength().Select(b => b.Value).ToList();
            for (int i = 0; i < programs.Count; i++)
            {
                var term = programs[i].ToLower().Trim();
                ProgramCounters.Add(ListOfSportsProgram.Count(ex => ex.Length != null && ex.Length.ToString()!.Contains(term)));
            }
            QueryPageResult<SportProgramVM> qpres = CommonMethods.GetPageResult(ListOfSportsProgram, sportProgramQueryParams);
            SportProgramQueryPageResult exqpres = new()
            {
                ListOfData = qpres.ListOfData,
                NextPage = qpres.NextPage,
                TotalCount = qpres.TotalCount,
                TotalPages = qpres.TotalPages,
                PreviousPage = qpres.PreviousPage,
                LastRowOnPage = qpres.LastRowOnPage,
                FirstRowOnPage = qpres.FirstRowOnPage,
                BodyfocusCounters = BodyfocusCounters,
                DifficultyCounters = DifficultyCounters,
                EquipmentCounters = EquipmentCounters,
                ProgramLengthCounters = ProgramCounters,
                TraningTypeCounters = TraningTypeCounters,
                ListOfSelectedFilters = ListOfSelectedFilters
            };







            return exqpres;

        }
    }
}
//if (!string.IsNullOrEmpty(sportProgramQueryParams.SortBy))
//{
//    if (sportProgramQueryParams.SortBy.Equals("Fname", StringComparison.OrdinalIgnoreCase))
//    {
//        // if (sportProgramQueryParams.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase))
//        Trainer = Trainer.OrderByDescending(p => p.Fname);
//        //else if (sportProgramQueryParams.SortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase))
//        //    Trainer = Trainer.OrderByDescending(p => p.RateId);

//    }
//    if (sportProgramQueryParams.SortBy.Equals("Exp_Years", StringComparison.OrdinalIgnoreCase))
//    {
//        // if (sportProgramQueryParams.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase))
//        Trainer = Trainer.OrderByDescending(p => p.Exp_Years);
//        //else if (sportProgramQueryParams.SortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase))
//        //    Trainer = Trainer.OrderByDescending(p => p.RateId);

//    }
//}