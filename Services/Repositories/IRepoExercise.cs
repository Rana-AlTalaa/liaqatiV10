namespace liaqatiV10.Services.Repositories
{
    public class IRepoExercise
    {
        private readonly LiaqatiDBContext _context;
        readonly IHttpContextAccessor _HttpContextAccessor;
        readonly IRepoFavorite _repoFavorite;

        public IRepoExercise(LiaqatiDBContext context, IHttpContextAccessor HttpContextAccessor, IRepoFavorite repoFavorite)
        {
            _context = context;
            _HttpContextAccessor = HttpContextAccessor;
            _repoFavorite = repoFavorite;
        }

        public async Task<Exercise> AddEntityAsync(Exercise Entity)
        {
            await _context.TblExercises.AddAsync(Entity);
            await SaveAsync();
            return Entity;
        }

        public async Task<Exercise> DeleteEntityAsync(Exercise Entity)
        {
            if (Entity != null)
            {
                _context.TblExercises.Remove(Entity);
                await SaveAsync();
                return Entity;
            }
            else
            {
                return new Exercise();
            }
        }


        public async Task<List<Exercise>> GetbyUserId(string id)
        {
            return await _context.TblExercises.Where(p =>p.UserId  == id).ToListAsync();
        }
        public async Task<Exercise> DeleteEntityAsync(string Id)
        {
            var article = await _context.TblExercises.FindAsync(Id);
            if (article != null)
            {
                _context.TblExercises.Remove(article);
                await SaveAsync();
                return article;
            }
            else
            {
                return new Exercise();
            }
        }

        public async Task<IEnumerable<Exercise>> GetAllAsync()
        {
            //.Include(Category => Category.Category).Include(com => com.comments)
            return await _context.TblExercises.ToListAsync();
        }

        public async Task<Exercise?> GetByIDAsync(string EntityId)
        {
            return await _context.TblExercises.FirstOrDefaultAsync(a => a.Id == EntityId);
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

        public async Task<Exercise> UpdateEntityAsync(Exercise Entity)
        {
            Exercise? article = await _context.TblExercises.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (article != null)
            {
                _context.TblExercises.Update(Entity);
                await SaveAsync();
                return Entity;

            }
            else
            {
                return new Exercise();
            }
        }
        private static decimal? ParseBurnEstimate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            if (decimal.TryParse(value.Trim(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            var match = System.Text.RegularExpressions.Regex.Match(value, @"\d+(?:\.\d+)?");
            if (match.Success && decimal.TryParse(match.Value, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out parsed))
                return parsed;

            return null;
        }

        public async Task<ExerciseQueryPageResult> SearchExercies(ExerciseQueryParamters exqParameters)
        {
            List<ExerciseVM> exercises2 = new();
            IQueryable<ExerciseVM> exercises = (await GetAllAsync()).Select(p =>
                                    new ExerciseVM()
                                    {
                                        Id = p.Id,
                                        Image = p.Image ?? "",
                                        Price = p.Price,
                                        Title = p.Title,
                                        BodyFocus = p.BodyFocus,
                                        BurnEstimate = p.BurnEstimate,
                                        Detail = p.Detail,
                                        ShortDescription = p.ShortDescription,
                                        Difficulty = p.Difficulty,
                                        Duration = p.Duration,
                                        Equipments = p.Equipments,
                                        Video = p.Video,
                                        UserId = p.UserId,
                                        TraningType = p.TraningType,
                                        RatePercentage = p.RatePercentage,
                                        DateCreated = p.CreatedDate,
                                        IsFavorite = 0
                                    }

        ).AsQueryable();
            if (_HttpContextAccessor.HttpContext is not null)
            {
                List<Favorite>? list;
                List<string?>? list2 = new();
                var user = _HttpContextAccessor.HttpContext.User;
                var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
                exercises2 = exercises.ToList();

                if (user?.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(userId))
                {
                    foreach (var item in exercises2)
                    {
                        item.IsFavorite = 0;
                    }
                }
                else
                {
                    list = await _repoFavorite.GetByUserIDAsync(userId);
                    if (list is not null)
                    {
                        list2 = list.Where(p => p.Type == "تمارين").Select(s => s.ExerciseId).ToList();
                        foreach (var item in exercises2)
                        {
                            item.IsFavorite = list2.Contains(item.Id) ? 2 : 1;
                        }
                    }
                }
                exercises = exercises2.AsQueryable();
            }

            List<AppliedFilters> ListOfSelectedFilters = new();
            if (!string.IsNullOrEmpty(exqParameters.UserId))
            {

                exercises = exercises.Where(p => p.UserId == exqParameters.UserId);
            }
            if (exqParameters.MinDuration != null)
            {
                exercises = exercises.Where(p => p.Duration >= exqParameters.MinDuration);
            }
            if (exqParameters.MaxDuration != null)
            {
                exercises = exercises.Where(p => p.Duration <= exqParameters.MaxDuration);
            }
            if (exqParameters.MaxDuration != null || exqParameters.MinDuration != null)
            {
                string minStr = exqParameters.MinDuration?.ToString() ?? "0";
                string maxStr = exqParameters.MaxDuration?.ToString() ?? "∞";
                ListOfSelectedFilters.Add(new AppliedFilters("Duration", $"{minStr} - {maxStr}"));
            }
            if (exqParameters.Min != null)
            {
                exercises = exercises.Where(p => ParseBurnEstimate(p.BurnEstimate) >= exqParameters.Min);
            }
            if (exqParameters.Max != null)
            {
                exercises = exercises.Where(p => ParseBurnEstimate(p.BurnEstimate) <= exqParameters.Max);
            }
            if (exqParameters.Min != null || exqParameters.Max != null)
            {
                string minBurn = exqParameters.Min?.ToString() ?? "0";
                string maxBurn = exqParameters.Max?.ToString() ?? "∞";
                ListOfSelectedFilters.Add(new AppliedFilters("BurnEstimate", $"{minBurn} - {maxBurn}"));
            }
            if (!string.IsNullOrEmpty(exqParameters.SearchTearm))
            {


                exercises = exercises.Where(p => p.Title != null && p.Title.ToLower().Contains(exqParameters.SearchTearm.ToLower()) || (p.ShortDescription != null && p.ShortDescription.ToLower().Contains(exqParameters.SearchTearm.ToLower())));
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(exqParameters.SearchTearm), propartyValue: exqParameters.SearchTearm));
            }
            if (!string.IsNullOrEmpty(exqParameters.Title))
            {


                exercises = exercises.Where(p => p.Title != null && p.Title.ToLower().Contains(exqParameters.Title.ToLower()));
                ListOfSelectedFilters.Add(new AppliedFilters(nameof(exqParameters.Title), propartyValue: exqParameters.Title));
            }
            if (exqParameters.BodyFocus is not null && exqParameters.BodyFocus.Count != 0)
            {
                List<ExerciseVM> ListOfExercises = new();
                foreach (var item in exqParameters.BodyFocus.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    ListOfExercises.AddRange(exercises.Where(p => p.BodyFocus != null && p.BodyFocus.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(exqParameters.BodyFocus), propartyValue: item));
                }
                exercises = ListOfExercises.DistinctBy(p => p.Id).AsQueryable();
            }
            if (exqParameters.TraningType is not null && exqParameters.TraningType.Count != 0)
            {
                List<ExerciseVM> ListOfExercises = new();
                foreach (var item in exqParameters.TraningType.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    ListOfExercises.AddRange(exercises.Where(p => p.TraningType != null && p.TraningType.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(exqParameters.TraningType), propartyValue: item));
                }
                exercises = ListOfExercises.DistinctBy(p => p.Id).AsQueryable();
            }
            if (exqParameters.Difficulty is not null && exqParameters.Difficulty.Count != 0)
            {
                List<ExerciseVM> ListOfExercises = new();
                foreach (var item in exqParameters.Difficulty)
                {
                    var term = item.ToString().ToLower().Trim();
                    ListOfExercises.AddRange(exercises.Where(p => p.Difficulty != null && p.Difficulty.ToString()!.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(exqParameters.Difficulty), propartyValue: item.ToString()));
                }
                exercises = ListOfExercises.DistinctBy(p => p.Id).AsQueryable();
            }

            if (exqParameters.Equipment is not null && exqParameters.Equipment.Count != 0)
            {
                List<ExerciseVM> ListOfExercises = new();
                foreach (var item in exqParameters.Equipment.Where(i => i is not null))
                {
                    var term = item!.ToLower().Trim();
                    ListOfExercises.AddRange(exercises.Where(p => p.Equipments != null && p.Equipments.ToLower().Trim().Contains(term)));
                    ListOfSelectedFilters.Add(new AppliedFilters(nameof(exqParameters.Equipment), propartyValue: item));
                }
                exercises = ListOfExercises.DistinctBy(p => p.Id).AsQueryable();
            }

            if (!string.IsNullOrEmpty(exqParameters.SortBy))
            {
                bool isDesc = string.Equals(exqParameters.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                if (exqParameters.SortBy.Equals(nameof(Exercise.Title), StringComparison.OrdinalIgnoreCase))
                {
                    exercises = isDesc ? exercises.OrderByDescending(p => p.Title) : exercises.OrderBy(p => p.Title);
                }
                else if (exqParameters.SortBy.Equals(nameof(Exercise.Price), StringComparison.OrdinalIgnoreCase))
                {
                    exercises = isDesc ? exercises.OrderByDescending(p => p.Price) : exercises.OrderBy(p => p.Price);
                }
                else if (exqParameters.SortBy.Equals(nameof(Exercise.Difficulty), StringComparison.OrdinalIgnoreCase))
                {
                    exercises = isDesc ? exercises.OrderByDescending(p => p.Difficulty) : exercises.OrderBy(p => p.Difficulty);
                }
                else if (exqParameters.SortBy.Equals(nameof(Exercise.Duration), StringComparison.OrdinalIgnoreCase))
                {
                    exercises = isDesc ? exercises.OrderByDescending(p => p.Duration) : exercises.OrderBy(p => p.Duration);
                }
                else if (exqParameters.SortBy.Equals(nameof(Exercise.RatePercentage), StringComparison.OrdinalIgnoreCase))
                {
                    exercises = isDesc ? exercises.OrderByDescending(p => p.RatePercentage) : exercises.OrderBy(p => p.RatePercentage);
                }
                else if (exqParameters.SortBy.Equals(nameof(Exercise.CreatedDate), StringComparison.OrdinalIgnoreCase))
                {
                    exercises = isDesc ? exercises.OrderByDescending(p => p.DateCreated) : exercises.OrderBy(p => p.DateCreated);
                }
            }
            List<int> BodyfocusCounters = new();
            List<string> bodyfocus = Database.GetListOfBodyFocus().Select(b => b.Value).ToList();
            foreach (var item in bodyfocus)
            {
                var term = item.ToLower().Trim();
                BodyfocusCounters.Add(exercises.Count(ex => ex.BodyFocus != null && ex.BodyFocus.ToLower().Trim().Contains(term)));
            }
            List<int> TraningTypeCounters = new();
            List<string> TraningType = Database.GetListOfTrainingType().Select(b => b.Value).ToList();
            foreach (var item in TraningType)
            {
                var term = item.ToLower().Trim();
                TraningTypeCounters.Add(exercises.Count(ex => ex.TraningType != null && ex.TraningType.ToLower().Trim().Contains(term)));
            }
            List<int> DifficultyCounters = new();
            List<string> Difficulty = Database.GetListOfDifficulty().Select(b => b.Value).ToList();
            foreach (var item in Difficulty)
            {
                var term = item.ToLower().Trim();
                DifficultyCounters.Add(exercises.Count(ex => ex.Difficulty != null && ex.Difficulty.ToString()!.ToLower().Trim() == term));
            }
            List<int> EquipmentCounters = new();
            List<string> Equipment = Database.GetListOfEquipment().Select(b => b.Value).ToList();
            foreach (var item in Equipment)
            {
                var term = item.ToLower().Trim();
                EquipmentCounters.Add(exercises.Count(ex => ex.Equipments != null && ex.Equipments.ToLower().Trim().Contains(term)));
            }
            QueryPageResult<ExerciseVM> qpres = CommonMethods.GetPageResult(exercises, exqParameters);
            ExerciseQueryPageResult exqpres = new()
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
                TraningTypeCounters = TraningTypeCounters,

            };


            return exqpres;
        }


    }
}
