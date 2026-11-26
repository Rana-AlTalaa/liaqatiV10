namespace liaqatiV10.Areas.Admin.Pages.Dashboard
{
    public class IndexModel : PageModel
    {

        private readonly LiaqatiDBContext _dbContext;
        private readonly UserManager<User> _usermanager;

        public IndexModel(LiaqatiDBContext dbContext, UserManager<User> usermanager)
        {
            _dbContext = dbContext;
            _usermanager = usermanager;
        }

        public Counters CountersModel { get; set; } = new();
        public LastOrdersViewModel? LastestOrders { get; set; }

        // بيانات رسم الإيرادات — ثلاث فترات قابلة للتبديل
        public ChartSeries RevenueWeek { get; set; } = new();
        public ChartSeries RevenueYear { get; set; } = new();
        public ChartSeries RevenueAll { get; set; } = new();

        // إيرادات أعلى الخدمات
        public List<ServiceRevenuePoint> ServicesRevenue { get; set; } = new();

        // ============ بيانات لوحة المدرب (الخبير) ============
        public TrainerConsultations TrainingConsultations { get; set; } = new();
        public List<SubscriberRow> LatestSubscribers { get; set; } = new();
        public RevenueCompare RevenueMonthly { get; set; } = new();
        public List<ServiceTypeSlice> RevenueByType { get; set; } = new();
        public ContentHealth HealthCheck { get; set; } = new();

        private static readonly string[] ArabicMonths =
        {
            "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
            "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر"
        };
        private static readonly string[] ArabicDays =
        {
            "الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت"
        };

        public async Task OnGet()
        {
            var ISAdmin = User.HasClaim(c => c.Type == Database.Admin && c.Value == "true");
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var today = DateTime.Today;
            var weekStart = today.AddDays(-6);
            var yearStart = new DateTime(today.Year, today.Month, 1).AddMonths(-11);

            // أساس استعلامات الإيراد: الأدمن الكل — الخبير فقط الطلبات التي تحوي خدماته
            var myDetails = _dbContext.TblOrder_Details.AsNoTracking()
                .Where(od => od.Service != null && od.Service.UserId == userid);

            // عمليات الرسم تعمل على طلبات مكتملة/موجود تاريخها فقط — بدون تتبّع (read-only)
            var ordersBase = _dbContext.TblOrder.AsNoTracking();

            if (ISAdmin)
            {
                CountersModel.SportProgramCount = await _dbContext.TblSportsProgram.AsNoTracking().CountAsync();
                CountersModel.MealPlanCount = await _dbContext.TblMealPlans.AsNoTracking().CountAsync();
                CountersModel.ExersiesCount = await _dbContext.TblExercises.AsNoTracking().CountAsync();
                CountersModel.HealthyCount = await _dbContext.TblHealthyRecipe.AsNoTracking().CountAsync();
                CountersModel.UsersCount = await _dbContext.Users.AsNoTracking().CountAsync();
                CountersModel.OrdersCount = await ordersBase.CountAsync();
                CountersModel.RevenuesTotal = await ordersBase.SumAsync(order => order.TotalPrice);
                CountersModel.ArticlesCount = await _dbContext.TblArticles.AsNoTracking().CountAsync();
                CountersModel.ProductsCount = await _dbContext.TblProducts.AsNoTracking().CountAsync();
                CountersModel.ExpertsCount = (await _usermanager.GetUsersForClaimAsync(new Claim(Database.Expert, "true"))).Count;

                CountersModel.RevenuesToday = await ordersBase
                    .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Date == today)
                    .SumAsync(o => o.TotalPrice);

                LastestOrders = new LastOrdersViewModel
                {
                    // مقارنة على .Date بدل المقارنة بالتاريخ والوقت معاً
                    Orders = await ordersBase.OrderByDescending(order => order.OrderDate).Include(o => o.User).Take(5).ToListAsync(),
                    NumderOfOrdersToday = await _dbContext.TblOrder
                        .CountAsync(order => order.OrderDate.HasValue && order.OrderDate.Value.Date == today)
                };
            }
            else
            {
                CountersModel.SportProgramCount = await _dbContext.TblSportsProgram.AsNoTracking()
                    .Where(i => i.Services != null && i.Services.UserId == userid).CountAsync();
                CountersModel.MealPlanCount = await _dbContext.TblMealPlans.AsNoTracking()
                    .Where(i => i.Services != null && i.Services.UserId == userid).CountAsync();
                CountersModel.ExersiesCount = await _dbContext.TblExercises.AsNoTracking()
                    .Where(i => i.UserId == userid).CountAsync();
                CountersModel.HealthyCount = await _dbContext.TblHealthyRecipe.AsNoTracking()
                    .Where(i => i.UserId == userid).CountAsync();
                CountersModel.ArticlesCount = await _dbContext.TblArticles.AsNoTracking()
                    .Where(i => i.UserId == userid).CountAsync();
                CountersModel.ProductsCount = await _dbContext.TblProducts.AsNoTracking()
                    .Where(i => i.Services != null && i.Services.UserId == userid).CountAsync();

                // إيراد الخبير من خدماته فقط (وليس من كل طلبات الموقع)
                CountersModel.RevenuesTotal = await myDetails.SumAsync(od => od.Price * od.Quantity);
                CountersModel.OrdersCount = await myDetails.Select(od => od.OrderId).Where(x => x != null).Distinct().CountAsync();
                CountersModel.RevenuesToday = await myDetails
                    .Where(od => od.Order != null && od.Order.OrderDate.HasValue && od.Order.OrderDate.Value.Date == today)
                    .SumAsync(od => od.Price * od.Quantity);

                LastestOrders = new LastOrdersViewModel
                {
                    Orders = await myDetails
                        .Where(od => od.Order != null)
                        .Select(od => od.Order!)
                        .Distinct()
                        .OrderByDescending(order => order.OrderDate).Take(5).ToListAsync(),
                    NumderOfOrdersToday = await myDetails
                        .Where(od => od.Order != null && od.Order.OrderDate.HasValue && od.Order.OrderDate.Value.Date == today)
                        .Select(od => od.OrderId).Where(x => x != null).Distinct().CountAsync()
                };

                // ===== استشارات المدرب: طابور بانتظار الرد + ردوده =====
                var pendingConsultations = _dbContext.TblConsultation.AsNoTracking()
                    .Where(c => c.Replyconsultations == null || !c.Replyconsultations.Any());

                TrainingConsultations.PendingCount = await pendingConsultations.CountAsync();
                TrainingConsultations.Pending = await pendingConsultations
                    .Include(c => c.User)
                    .Include(c => c.Category)
                    .OrderByDescending(c => c.CreatedDate)
                    .ThenBy(c => c.Title)
                    .Take(5)
                    .ToListAsync();

                TrainingConsultations.MyRepliesCount = await _dbContext.TblReplyconsultation.AsNoTracking()
                    .CountAsync(r => r.UserId == userid);
                TrainingConsultations.MyRepliesThisWeek = await _dbContext.TblReplyconsultation.AsNoTracking()
                    .CountAsync(r => r.UserId == userid && r.CreatedDate != null && r.CreatedDate >= weekStart);

                // متوسط زمن أول رد (بالساعات) على آخر 30 رداً — حساب في الذاكرة
                var myReplyTimes = await _dbContext.TblReplyconsultation.AsNoTracking()
                    .Where(r => r.UserId == userid && r.CreatedDate != null
                        && r.Consultations != null && r.Consultations.CreatedDate != null)
                    .OrderByDescending(r => r.CreatedDate)
                    .Select(r => new { ReplyAt = r.CreatedDate!.Value, AskedAt = r.Consultations!.CreatedDate!.Value })
                    .Take(30)
                    .ToListAsync();

                var responseHours = myReplyTimes
                    .Select(r => (r.ReplyAt - r.AskedAt).TotalHours)
                    .Where(h => h >= 0)
                    .ToList();
                if (responseHours.Count > 0)
                {
                    TrainingConsultations.AvgFirstReplyHours = Math.Round(responseHours.Average(), 1);
                }

                // ===== آخر المشتركين في خدمات المدرب =====
                LatestSubscribers = await myDetails
                    .Where(od => od.Order != null && od.Order.User != null)
                    .OrderByDescending(od => od.Order!.OrderDate)
                    .Select(od => new SubscriberRow
                    {
                        Name = ((od.Order!.User!.Fname ?? "") + " " + (od.Order.User.Lname ?? "")).Trim(),
                        ServiceTitle = od.Service!.Title ?? "خدمة",
                        Total = od.Price * od.Quantity,
                        OrderDate = od.Order.OrderDate
                    })
                    .Take(5)
                    .ToListAsync();

                // ===== مقارنة إيراد هذا الشهر بالشهر الماضي =====
                var monthStart = new DateTime(today.Year, today.Month, 1);
                var previousMonthStart = monthStart.AddMonths(-1);

                RevenueMonthly.ThisMonth = await myDetails
                    .Where(od => od.Order != null && od.Order.OrderDate != null && od.Order.OrderDate >= monthStart)
                    .SumAsync(od => od.Price * od.Quantity);
                RevenueMonthly.PreviousMonth = await myDetails
                    .Where(od => od.Order != null && od.Order.OrderDate != null
                        && od.Order.OrderDate >= previousMonthStart && od.Order.OrderDate < monthStart)
                    .SumAsync(od => od.Price * od.Quantity);

                // ===== توزيع الإيراد حسب نوع الخدمة =====
                var perService = await myDetails
                    .Where(od => od.ServiceId != null)
                    .GroupBy(od => od.ServiceId)
                    .Select(g => new { ServiceId = g.Key!, Total = g.Sum(od => od.Price * od.Quantity) })
                    .ToListAsync();

                if (perService.Count > 0)
                {
                    var serviceIds = perService.Select(p => p.ServiceId).ToList();
                    var typeFlags = await _dbContext.TblServices.AsNoTracking()
                        .Where(s => serviceIds.Contains(s.Id))
                        .Select(s => new
                        {
                            s.Id,
                            IsMeal = s.MealPlans != null,
                            IsSport = s.SportsProgram != null,
                            IsProduct = s.Products != null
                        })
                        .ToListAsync();

                    var flagsById = typeFlags.ToDictionary(f => f.Id!, f => f);
                    RevenueByType = perService
                        .GroupBy(p =>
                        {
                            if (flagsById.TryGetValue(p.ServiceId, out var f))
                            {
                                if (f.IsMeal) return "أنظمة غذائية";
                                if (f.IsSport) return "أنظمة رياضية";
                                if (f.IsProduct) return "منتجات";
                            }
                            return "خدمات أخرى";
                        })
                        .Select(g => new ServiceTypeSlice { Name = g.Key, Revenue = g.Sum(x => x.Total) })
                        .OrderByDescending(s => s.Revenue)
                        .ToList();
                }

                // ===== صحة المحتوى: ما يحتاج مراجعة من محتوى المدرب =====
                HealthCheck.UnavailableServices = await _dbContext.TblServices.AsNoTracking()
                    .CountAsync(s => s.UserId == userid && !s.IsAvailable);
                HealthCheck.LowRatedServices = await _dbContext.TblServices.AsNoTracking()
                    .CountAsync(s => s.UserId == userid && s.RatePercentage != null && s.RatePercentage < 50);
                HealthCheck.UnavailableRecipes = await _dbContext.TblHealthyRecipe.AsNoTracking()
                    .CountAsync(r => r.UserId == userid && !r.IsAvailable);
            }

            // ================= رسوم الإيرادات من البيانات الفعلية =================

            // آخر 7 أيام — يس + فحص سطر: الحساب بعمق الـ تفاصيل للجميع لتفادي تعارض العملات
            var weekRows = (ISAdmin)
                ? await ordersBase
                    .Where(o => o.OrderDate.HasValue && o.OrderDate.Value.Date >= weekStart && o.OrderDate.Value.Date <= today)
                    .GroupBy(o => o.OrderDate!.Value.Date)
                    .Select(g => new { Day = g.Key, Total = g.Sum(o => o.TotalPrice) ?? 0 })
                    .ToListAsync()
                : await myDetails
                    .Where(od => od.Order != null && od.Order.OrderDate.HasValue
                        && od.Order.OrderDate.Value.Date >= weekStart && od.Order.OrderDate.Value.Date <= today)
                    .GroupBy(od => od.Order!.OrderDate!.Value.Date)
                    .Select(g => new { Day = g.Key, Total = g.Sum(od => od.Price * od.Quantity) })
                    .ToListAsync();

            foreach (var offset in Enumerable.Range(0, 7))
            {
                var day = weekStart.AddDays(offset);
                RevenueWeek.Categories.Add(ArabicDays[(int)day.DayOfWeek]);
                var row = weekRows.FirstOrDefault(r => r.Day == day.Date);
                RevenueWeek.Data.Add(row?.Total ?? 0);
            }

            // آخر 12 شهر
            var yearRows = (ISAdmin)
                ? await ordersBase
                    .Where(o => o.OrderDate.HasValue && o.OrderDate.Value >= yearStart)
                    .GroupBy(o => new { o.OrderDate!.Value.Year, o.OrderDate!.Value.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(o => o.TotalPrice) ?? 0 })
                    .ToListAsync()
                : await myDetails
                    .Where(od => od.Order != null && od.Order.OrderDate.HasValue && od.Order.OrderDate.Value >= yearStart)
                    .GroupBy(od => new { od.Order!.OrderDate!.Value.Year, od.Order!.OrderDate!.Value.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(od => od.Price * od.Quantity) })
                    .ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var month = yearStart.AddMonths(i);
                RevenueYear.Categories.Add(ArabicMonths[month.Month - 1]);
                var row = yearRows.FirstOrDefault(r => r.Year == month.Year && r.Month == month.Month);
                RevenueYear.Data.Add(row?.Total ?? 0);
            }

            // كل الفترات: مجمّعة بالسنة — DefaultIfEmpty على IQueryable لا تُترجم EF، لذا نجلب السنوات للذاكرة
            var yearsQuery = ISAdmin
                ? ordersBase.Where(o => o.OrderDate.HasValue).Select(o => o.OrderDate!.Value.Year)
                : myDetails.Where(od => od.Order != null && od.Order.OrderDate.HasValue)
                    .Select(od => od.Order!.OrderDate!.Value.Year);
            var years = await yearsQuery.ToListAsync();
            var minYear = years.Count > 0 ? years.Min() : today.Year;

            var allRows = (ISAdmin)
                ? await ordersBase
                    .Where(o => o.OrderDate.HasValue)
                    .GroupBy(o => o.OrderDate!.Value.Year)
                    .Select(g => new { Year = g.Key, Total = g.Sum(o => o.TotalPrice) ?? 0 })
                    .ToListAsync()
                : await myDetails
                    .Where(od => od.Order != null && od.Order.OrderDate.HasValue)
                    .GroupBy(od => od.Order!.OrderDate!.Value.Year)
                    .Select(g => new { Year = g.Key, Total = g.Sum(od => od.Price * od.Quantity) })
                    .ToListAsync();

            for (var y = minYear; y <= today.Year; y++)
            {
                RevenueAll.Categories.Add(y.ToString());
                RevenueAll.Data.Add(allRows.FirstOrDefault(r => r.Year == y)?.Total ?? 0);
            }

            // أعلى الخدمات إيراداً (رسم الأعمدة) — للخبير خدماته فقط
            var servicesRevenueQuery = _dbContext.TblOrder_Details.AsNoTracking()
                .Where(od => od.Service != null && od.Service.Title != null);

            if (!ISAdmin)
            {
                servicesRevenueQuery = servicesRevenueQuery.Where(od => od.Service!.UserId == userid);
            }

            ServicesRevenue = await servicesRevenueQuery
                .GroupBy(od => od.Service!.Title)
                .Select(g => new ServiceRevenuePoint
                {
                    Name = g.Key!,
                    Revenue = g.Sum(od => od.Price * od.Quantity)
                })
                .OrderByDescending(x => x.Revenue)
                .Take(5)
                .ToListAsync();
        }


        public class Counters
        {
            public int SportProgramCount { get; set; }
            public int MealPlanCount { get; set; }
            public int ExersiesCount { get; set; }
            public int HealthyCount { get; set; }
            public int UsersCount { get; set; }
            public int ExpertsCount { get; set; }
            public int OrdersCount { get; set; }
            public int ArticlesCount { get; set; }
            public int ProductsCount { get; set; }
            public double? RevenuesTotal { get; set; }
            public double? RevenuesToday { get; set; }
        }

        public class ChartSeries
        {
            public List<string> Categories { get; set; } = new();
            public List<double?> Data { get; set; } = new();
        }

        public class ServiceRevenuePoint
        {
            public string Name { get; set; } = "";
            public double Revenue { get; set; }
        }

        // ======== نماذج لوحة المدرب ========
        public class TrainerConsultations
        {
            public int PendingCount { get; set; }
            public int MyRepliesCount { get; set; }
            public int MyRepliesThisWeek { get; set; }
            public double? AvgFirstReplyHours { get; set; }
            public List<Consultation> Pending { get; set; } = new();
        }

        public class SubscriberRow
        {
            public string Name { get; set; } = "";
            public string ServiceTitle { get; set; } = "";
            public double Total { get; set; }
            public DateTime? OrderDate { get; set; }
        }

        public class RevenueCompare
        {
            public double ThisMonth { get; set; }
            public double PreviousMonth { get; set; }
            public double Diff => ThisMonth - PreviousMonth;

            // null حين لا توجد إيرادات سابقة للمقارنة (لا نعرض نسبة وهمية)
            public int? Percent
            {
                get
                {
                    if (PreviousMonth <= 0) return null;
                    return (int)Math.Round((ThisMonth - PreviousMonth) / PreviousMonth * 100);
                }
            }
        }

        public class ServiceTypeSlice
        {
            public string Name { get; set; } = "";
            public double Revenue { get; set; }
        }

        public class ContentHealth
        {
            public int UnavailableServices { get; set; }
            public int LowRatedServices { get; set; }
            public int UnavailableRecipes { get; set; }
            public int TotalIssues => UnavailableServices + LowRatedServices + UnavailableRecipes;
        }
    }
}
