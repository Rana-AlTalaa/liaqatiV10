namespace liaqatiV10.Services.Repositories
{
    public class IRepoUser
    {
        private readonly LiaqatiDBContext _context;
        private readonly UserManager<User> _userManager;

        public IRepoUser(LiaqatiDBContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<IEnumerable<User>> GetAllTrainerAsync()
        {

            List<User> users = (await _userManager.GetUsersForClaimAsync(new Claim("Expert", "true"))).ToList();



            //.Include(Category => Category.Category).Include(com => com.comments)
            return users;
        }
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            //.Include(Category => Category.Category).Include(com => com.comments)
            return await _userManager.Users.ToListAsync();
        }

        // قراءة خفيفة: عدد محدود من المستخدمين بدون تتبع — بدل جلب الجدول كاملاً
        public async Task<List<User>> GetTopAsync(int count)
        {
            return await _userManager.Users.AsNoTracking().Take(count).ToListAsync();
        }

        // قراءة خفيفة: عدد محدود من مستخدمي دور معيّن — بدل GetUsersInRoleAsync الذي يجلب الكل
        public async Task<List<User>> GetTopInRoleAsync(string roleName, int count)
        {
            var roleId = await _context.Roles.Where(r => r.Name == roleName).Select(r => r.Id).FirstOrDefaultAsync();
            if (roleId == null)
            {
                return new List<User>();
            }

            return await _userManager.Users
                .Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == roleId))
                .AsNoTracking()
                .Take(count)
                .ToListAsync();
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

        public async Task<QueryPageResult<User>> SearchUser(UserQueryParamters userqParameters)
        {
            IQueryable<User> Users = (await GetAllAsync()).AsQueryable();
            if (!string.IsNullOrEmpty(userqParameters.Role))
            {
                if (userqParameters.Role == "Traniers" || string.Equals(userqParameters.Role, "Trainers", StringComparison.OrdinalIgnoreCase))
                {
                    Users = (await GetAllTrainerAsync()).AsQueryable();

                }
            }
            if (!string.IsNullOrEmpty(userqParameters.Name))
            {
                var term = userqParameters.Name.ToLower();
                Users = Users.Where(p =>
                    (p.Fname != null && p.Fname.ToLower().Contains(term)) ||
                    (p.Lname != null && p.Lname.ToLower().Contains(term))
                );
            }
            if (!string.IsNullOrEmpty(userqParameters.Specialization))
            {
                Users = Users.Where(p => p.Specialization != null && p.Specialization.ToLower().Trim().Contains(userqParameters.Specialization.ToLower().Trim()));
            }

            if (!string.IsNullOrEmpty(userqParameters.SortBy))
            {
                bool isDesc = string.Equals(userqParameters.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                if (userqParameters.SortBy.Equals(nameof(Models.User.Fname), StringComparison.OrdinalIgnoreCase))
                {
                    Users = isDesc ? Users.OrderByDescending(p => p.Fname) : Users.OrderBy(p => p.Fname);
                }
                else if (userqParameters.SortBy.Equals(nameof(Models.User.Lname), StringComparison.OrdinalIgnoreCase))
                {
                    Users = isDesc ? Users.OrderByDescending(p => p.Lname) : Users.OrderBy(p => p.Lname);
                }
                else if (userqParameters.SortBy.Equals(nameof(Models.User.DateOfBirth), StringComparison.OrdinalIgnoreCase))
                {
                    Users = isDesc ? Users.OrderByDescending(p => p.DateOfBirth) : Users.OrderBy(p => p.DateOfBirth);
                }
                else if (userqParameters.SortBy.Equals(nameof(Models.User.Email), StringComparison.OrdinalIgnoreCase))
                {
                    Users = isDesc ? Users.OrderByDescending(p => p.Email) : Users.OrderBy(p => p.Email);
                }
                else if (userqParameters.SortBy.Equals(nameof(Models.User.Exp_Years), StringComparison.OrdinalIgnoreCase))
                {
                    Users = isDesc ? Users.OrderByDescending(p => p.Exp_Years) : Users.OrderBy(p => p.Exp_Years);
                }
            }
            QueryPageResult<User> qpres = CommonMethods.GetPageResult(Users, userqParameters);
            return qpres;
        }


        public async Task<QueryPageResult<ExpertsViewModel>> SearchExperts(ExpertQueryParamters userqParameters)
        {
            IQueryable<ExpertsViewModel> Users = (await _userManager.GetUsersForClaimAsync(new System.Security.Claims.Claim(Database.Expert, "true"))).Where(user => user.Active != false).Select(user => new ExpertsViewModel() {Id=user.Id, FullName = string.Concat(user.Fname, " ", user.Lname), Instagram = user.Instagram, WhatsApp = user.WhatsApp, Photo = user.Photo, Specialization = user.Specialization, Twitter = user.Twitter }).AsQueryable(); ;

            if (!string.IsNullOrEmpty(userqParameters.Name))
            {
                Users = Users.Where(p => p.FullName!.ToLower().Contains(userqParameters.Name.ToLower()));
            }
            if (!string.IsNullOrEmpty(userqParameters.Specialization))
            {
                Users = Users.Where(p => p.Specialization != null && p.Specialization.ToLower().Trim().Contains(userqParameters.Specialization.ToLower().Trim()));
            }
            QueryPageResult<ExpertsViewModel> qpres = CommonMethods.GetPageResult(Users, userqParameters);
            return qpres;
        }




        public async Task<User?> GetByIDAsync(string EntityId)
        {
            return await _context.Users.FirstOrDefaultAsync(a => a.Id == EntityId);
        }


        public async Task<User> UpdateEntityAsync(User Entity)
        {
            User? user = await _context.Users.FirstOrDefaultAsync(a => a.Id == Entity.Id);
            if (user != null)
            {
                if (!ReferenceEquals(user, Entity))
                {
                    user.Fname = Entity.Fname;
                    user.Lname = Entity.Lname;
                    user.Active = Entity.Active;
                    user.Exp_Years = Entity.Exp_Years;
                    user.Wieght = Entity.Wieght;
                    user.Height = Entity.Height;
                    user.Gender = Entity.Gender;
                    user.Specialization = Entity.Specialization;
                    user.Photo = Entity.Photo;
                    user.WhatsApp = Entity.WhatsApp;
                    user.Twitter = Entity.Twitter;
                    user.Instagram = Entity.Instagram;
                    user.DateOfBirth = Entity.DateOfBirth;
                    user.Address = Entity.Address;
                }
                await _userManager.UpdateAsync(user);
                return user;
            }
            else
            {
                return new User();
            }
        }


    }
}
