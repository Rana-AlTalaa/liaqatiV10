using Microsoft.AspNetCore.Mvc.Rendering;

namespace liaqatiV10.Data
{
    public static class Database
    {
        public static string AdminPolicy => "AdminPolicy";
        public static string ExpertPolicy => "ExpertPolicy";
        public static string UserPolicy => "UserPolicy";
        public static string ManagerPolicy => "ManagerPolicy";
        public static string Admin => "Admin";
        public static string Expert => "Expert";
        public static string Disabled => "Disabled";
        public static string User => "User";

        public static string PerventDisabledPolicy => "PerventDisabledPolicy";
        public static string LoggedInPolicy => "LoggedInPolicy";

        public static List<string> AppClaimTypes = new()
        {
            Admin,
            Expert,
            User,
            Disabled
        };

        public static Dictionary<string, string> GetListOfTargets() => new() {
            { nameof(Product), "المنتجات" },
            { nameof(SportsProgram), "البرامج الرياضية" },
            { nameof(HealthyRecipe), "الوصفات الصحية" },
            { nameof(MealPlans), "الأنظمة الرياضية" },
            { nameof(Exercise), "التمارين" },
            { nameof(Article), "المقالات" },
            { nameof(Consultation), "استشارات" },
        };

        public static List<SelectListItem> GetListOfProgramLength() => new() {
            new SelectListItem { Text = "1", Value = "1" },
            new SelectListItem { Text = "2", Value = "2" },
            new SelectListItem { Text = "4", Value = "4" },
            new SelectListItem { Text = "8", Value = "8" },
        };

        public static List<SelectListItem> GetListOfMealPlanLength() => new() {
            new SelectListItem { Text = "1", Value = "1" },
            new SelectListItem { Text = "2", Value = "2" },
            new SelectListItem { Text = "4", Value = "4" },
            new SelectListItem { Text = "8", Value = "8" },
        };

        public static List<SelectListItem> GetListOfMealType() => new() {
            new SelectListItem { Value = "وجبة الإفطار", Text = "وجبة الإفطار" },
            new SelectListItem { Value = "وجبة غداء", Text = "وجبة غداء" },
            new SelectListItem { Value = "وجبة عشاء", Text = "وجبة عشاء" },
            new SelectListItem { Value = "وجبة خفيفة", Text = "وجبة خفيفة" },
            new SelectListItem { Value = "حلوى", Text = "حلوى" },
            new SelectListItem { Value = "طبق جانبي", Text = "طبق جانبي" },
        };

        public static List<SelectListItem> GetListOfDietaryType() => new() {
            new SelectListItem { Value = "نباتي", Text = "نباتي" },
            new SelectListItem { Value = "حيواني", Text = "حيواني" },
        };

        public static List<SelectListItem> GetListOfBodyFocus() => new() {
            new SelectListItem { Text = "الجسم السفلي من الجسم", Value = " الجسم السفلي من الجسم" },
            new SelectListItem { Text = "الجزء العلوي من الجسم", Value = "الجزء العلوي من الجسم" },
            new SelectListItem { Text = "جوهر", Value = "جوهر" },
            new SelectListItem { Text = "الجسم بالكامل", Value = "الجسم بالكامل" },
        };

        public static List<SelectListItem> GetListOfTrainingType() => new() {
            new SelectListItem { Text = "HIIT", Value = "HIIT" },
            new SelectListItem { Text = "بيلاتيس", Value = "بيلاتيس" },
            new SelectListItem { Text = "كيتل بيل", Value = "كيتل بيل" },
            new SelectListItem { Text = "الكيك بوكسينغ", Value = "الكيك بوكسينغ" },
            new SelectListItem { Text = "التنغيم", Value = "التنغيم" },
            new SelectListItem { Text = "التوازن / الرشاقة", Value = "التوازن / الرشاقة" },
            new SelectListItem { Text = "بليومترك", Value = "بليومترك" },
            new SelectListItem { Text = "باري", Value = "باري" },
            new SelectListItem { Text = "اليوغا", Value = "اليوغا" },
            new SelectListItem { Text = "الاحماء / التبريد", Value = "الاحماء / التبريد" },
            new SelectListItem { Text = "تأثير ضعيف", Value = "تأثير ضعيف" },
            new SelectListItem { Text = "التمدد / المرونة", Value = "التمدد / المرونة" },
            new SelectListItem { Text = "القلب والأوعية الدموية", Value = "القلب والأوعية الدموية" },
            new SelectListItem { Text = "تدريب القوة", Value = "تدريب القوة" },
        };

        public static List<SelectListItem> GetListOfEquipment() => new() {
            new SelectListItem { Text = "لا معدات", Value = "لا معدات" },
            new SelectListItem { Text = "الدمبل", Value = "الدمبل" },
            new SelectListItem { Text = "حصيرة", Value = "حصيرة" },
            new SelectListItem { Text = "مقعد", Value = "مقعد" },
            new SelectListItem { Text = "حزام التمارين الرياضية", Value = "حزام التمارين الرياضية" },
            new SelectListItem { Text = "حبل قفز", Value = "حبل قفز" },
            new SelectListItem { Text = "كيتل بيل", Value = "كيتل بيل" },
            new SelectListItem { Text = "كرة طبية", Value = "كرة طبية" },
            new SelectListItem { Text = "فيزيو بول", Value = "فيزيو بول" },
            new SelectListItem { Text = "كيس الرمل", Value = "كيس الرمل" },
            new SelectListItem { Text = "اسطوانة رغوة", Value = "اسطوانة رغوة" },
            new SelectListItem { Text = "خطوة التمرين", Value = "خطوة التمرين" },
            new SelectListItem { Text = "آخر", Value = "آخر" },
        };

        public static List<SelectListItem> GetListOfDifficulty() => new() {
            new SelectListItem { Text = "1", Value = "1" },
            new SelectListItem { Text = "2", Value = "2" },
            new SelectListItem { Text = "3", Value = "3" },
        };

        // ------------------------------------------------------------------
        // بيانات السيد: صُغّرت إلى صفّين لكل جدول لتسريع البناء والـ migrations.
        // البيانات الكاملة (195 صفًا) انتقلت إلى Data/SeedData.sql — يُنفَّذ مرة
        // واحدة على القاعدة بعد إنشائها (sqlcmd -i SeedData.sql).
        // ------------------------------------------------------------------

        public static List<Notification> GetListOfNotifications() => new()
        {
            new Notification { Id = "1", Title = "اشعار 1", Text = "نص الاشعار الأول", DATE = new DateTime(2023, 5, 1), Time = new DateTime(2023, 5, 1, 10, 30, 0), UserId = "1" },
            new Notification { Id = "2", Title = "اشعار 2", Text = "نص الاشعار الثاني", DATE = new DateTime(2023, 4, 30), Time = new DateTime(2023, 4, 30, 12, 15, 0), UserId = "1" },
        };

        public static List<Consultation> GetListOfConsultation() => new()
        {
            new Consultation { Id = "1", Title = "استشارة 1", UserId = "1", CategoryId = "13", CreatedDate = new DateTime(2023, 5, 1), Description = "وصف الاستشارة الأولى" },
            new Consultation { Id = "2", Title = "استشارة 2", UserId = "1", CategoryId = "14", CreatedDate = new DateTime(2023, 4, 18), Description = "وصف الاستشارة الثانية" },
        };

        public static List<Replyconsultation> GetListOfReplyconsultation() => new()
        {
            new Replyconsultation { Id = "1", consId = "1", UserId = "1", Reply = "رد الخبير على الاستشارة الأولى" },
            new Replyconsultation { Id = "2", consId = "2", UserId = "1", Reply = "رد الخبير على الاستشارة الثانية" },
        };

        public static List<SportsProgram> GetListOfSportsProgram() => new()
        {
            new SportsProgram { Id = "100", Length = 4, Duration = 34, BodyFocus = "الجسم السفلي", Difficulty = 3, Equipment = "خطوة التمرين ، الدمبل ، حزام التمرين", TrainingType = "تدريب القوة", Image = "/Images/Program/10.jpg", RatePercentage = 20, Video = "https://www.youtube.com/embed/q-hSDZspXVQ", BurnEstimate = "50-250", Trainer = "أحمد صبح" },
            new SportsProgram { Id = "101", Length = 1, Duration = 37, BodyFocus = "كل الجسم", Difficulty = 3, Equipment = "الدمبل ، حزام التمرين ، الكتيل بيل ، حصيرة ، بدون معدات", TrainingType = "القلب والأوعية الدموية ، تأثير منخفض ، تدريب القوة", Image = "/Images/Program/11.jpg", RatePercentage = 27, Video = "https://www.youtube.com/embed/q-hSDZspXVQ", BurnEstimate = "50-100", Trainer = "أحمد صبح" },
        };

        // القائمة الكاملة (1–14): سجلات البذر الأخرى (Services/Articles/Consultation)
        // تشير إلى تصنيفات 5، 9، 13، 14 — يجب أن تكون موجودة قبل إدراجها وإلا فشل FK
        public static List<Category> GetListOfCategories() => new()
        {
            new Category { Id = "1", Name = "طبق رئيسي", Target = GetListOfTargets()[nameof(HealthyRecipe)] },
            new Category { Id = "2", Name = "أكل صحي", Target = GetListOfTargets()[nameof(HealthyRecipe)] },
            new Category { Id = "3", Name = "المكملات الغذائية", Target = GetListOfTargets()[nameof(Product)] },
            new Category { Id = "4", Name = "الاجهزة الرياضية", Target = GetListOfTargets()[nameof(Product)] },
            new Category { Id = "5", Name = "حلوى", Target = GetListOfTargets()[nameof(HealthyRecipe)] },
            new Category { Id = "6", Name = "الأنظمة الحديثة", Target = GetListOfTargets()[nameof(MealPlans)] },
            new Category { Id = "8", Name = "عامة", Target = GetListOfTargets()[nameof(Product)] },
            new Category { Id = "9", Name = "الصيام المتقطع", Target = GetListOfTargets()[nameof(Article)] },
            new Category { Id = "10", Name = "رياضة", Target = GetListOfTargets()[nameof(Product)] },
            new Category { Id = "11", Name = "مرض السكري", Target = GetListOfTargets()[nameof(Product)] },
            new Category { Id = "12", Name = "شرب المياة", Target = GetListOfTargets()[nameof(Product)] },
            new Category { Id = "13", Name = "لياقة بدنية", Target = GetListOfTargets()[nameof(Consultation)] },
            new Category { Id = "14", Name = "استشارات عامة", Target = GetListOfTargets()[nameof(Consultation)] },
        };

        public static List<User> GetListOfUsers() => new()
        {
            // SecurityStamp وConcurrencyStamp في IdentityUser قيمهما الافتراضية Guid.NewGuid()
            // (ديناميكية) — نثبّتهما بقيم حرفية حتى لا يتغيّر الموديل مع كل بناء
            new User { Id = "1", Active = false, Wieght = 120, Height = 120, Gender = Gender.Male, Photo = "ssssssssssssssss", Fname = "sssssssssssssss", Lname = "sssssssssssssss", Exp_Years = 10, SecurityStamp = "seed-user-stamp-1", ConcurrencyStamp = "seed-user-concurrency-1" },
        };

        public static List<Comment_Servies> GetListOfComments_service() => new()
        {
            new Comment_Servies { Id = "100", Comment = "أفضل موقع رياضي أستخدمته رائع", commentFor = "برنامج رياضي", Date = new DateTime(2022, 3, 3), repliedFor = "mdd", ServicesId = "100", RatePercentage = 10, Image = "", Name = "ALAA" },
        };

        public static List<Order> GetListOfOrders() => new()
        {
            new Order { Id = "1", OrderDate = new DateTime(2021, 5, 1), DiscountCode = "#15ar12", OrderStatus = 0, UserId = "1", TotalPrice = 800 },
            new Order { Id = "2", OrderDate = new DateTime(2021, 5, 1), DiscountCode = "#13da32", OrderStatus = 1, UserId = "1", TotalPrice = 860 },
        };

        public static List<Order_Details> GetListOfOrdersDetails() => new()
        {
            new Order_Details { Id = "1", OrderId = "1", Price = 100, RateId = 1, Quantity = 2, ServiceId = "21" },
            new Order_Details { Id = "2", OrderId = "1", Price = 100, RateId = 1, Quantity = 2, ServiceId = "21" },
        };

        public static List<Achievement> GetListOfAchievements() => new()
        {
            new Achievement { Id = "achievement-1", Title = "برامج تدريب لتحسين اللياقة", FromDate = new DateTime(1997, 7, 5) },
            new Achievement { Id = "achievement-2", Title = "أساسيات التغذية السليمة", FromDate = new DateTime(2003, 6, 8) },
        };

        // كل كيان فرعي (Product/MealPlans/SportsProgram) يشارك مفتاحه الأساسي مع Service
        // ([ForeignKey(nameof(Id))]) — لكل منتج/وجبة/برنامج يجب أن توجد خدمة بنفس Id
        // وإلا فشل FK_TblMealPlans_TblServices_Id ونظائرها عند تطبيق الترحيل
        public static List<Service> GetListOfOServies() => new()
        {
            new Service { Id = "1", Description = "أسبوع من المرح وتدريب مكثف للجزء السفلي من الجسم", Price = 19.99, CategoryId = "1", RatePercentage = 20, Title = "أسبوع من المرح وتدريب مكثف للجزء السفلي" },
            new Service { Id = "2", Title = "خطة وجبات الأسبوع", Description = "وصف الخدمة", Price = 19.99, CategoryId = "6" },
            new Service { Id = "21", Title = "دمبل 5 كجم", Description = "وصف الخدمة", Price = 100, CategoryId = "4" },
            new Service { Id = "22", Title = "أوزان أولمبية", Description = "وصف الخدمة", Price = 250, CategoryId = "4" },
            new Service { Id = "100", Title = "برنامج رياضي للجسم السفلي", Description = "وصف الخدمة", Price = 350, CategoryId = "5" },
            new Service { Id = "101", Title = "تحدي للياقة البدنية لمدة 5 أيام مجانًا", Description = "وصف الخدمة", Price = 100, CategoryId = "5" },
        };

        public static List<Product> GetListOfProducts() => new()
        {
            new Product { Id = "21", ImgUrl = "/Images/Product/Dumbbell3.jfif", Discount = 20 },
            new Product { Id = "22", ImgUrl = "/Images/Product/LiveupOlympic.jpg" },
        };

        public static List<Exercise> GetListOfExercise() => new()
        {
            new Exercise { Id = "1", TraningType = "تدريب القوة", BurnEstimate = "50-250", Title = "اليوجا الصباحية للجسم بالكامل", Price = 0, BodyFocus = "الجسم بالكامل", Detail = "وصف التمرين", Difficulty = 3, Duration = 27, Image = "Images/Exercise/31.jpg", Video = "https://www.youtube.com/watch?v=w5y3Zl1F5Vs", Equipments = "حصيرة ، معدات اليوجا" },
            new Exercise { Id = "2", TraningType = "القلب والأوعية الدموية", BurnEstimate = "50-250", Title = "تمارين تقوية الجسم بالكامل وتمارين القلب", Price = 0, BodyFocus = "الجسم بالكامل", Detail = "وصف التمرين", Difficulty = 3, Duration = 23, Image = "Images/Exercise/32.jpg", Video = "https://www.youtube.com/watch?v=R58oVgVgRlc", Equipments = "حصيرة ، دمبل" },
        };

        public static List<Exercies_program> GetListOfExerciesprogram() => new()
        {
            // SportsProgramId يشير لبرنامج موجود في التحميل (100) — كان 102 (غير موجود) ويسقط FK
            new Exercies_program { Id = "1", SportsProgramId = "100", ExerciseId = "1", Day = 1, Week = 1 },
            new Exercies_program { Id = "2", SportsProgramId = "100", ExerciseId = "2", Day = 2, Week = 1 },
        };

        public static List<HealthyRecipe> GetListHealthyRecipe() => new()
        {
            new HealthyRecipe { Id = "65", Image = "/Images/HealthyRecipes/1.jpg", MealType = "وجبة الإفطار", DietaryType = "حيواني", PrepTime = 12, Calories = 250, Total_Carbohydrate = 6, Protein = 24, Ingredients = "بيضات كاملة", PreparationMethod = "طريقة التحضير", Description = "وصف الوصفة", Price = 0, RatePercentage = 0, ShortDescription = "", Title = "فاهيتا أومليت مفتوح الوجه" },
            new HealthyRecipe { Id = "66", Image = "/Images/HealthyRecipes/2.jpg", MealType = "طبق جانبي,وجبة غداء", DietaryType = "حيواني", PrepTime = 15, Calories = 269, Total_Carbohydrate = 30, Protein = 26, Ingredients = "ريحان طازج", PreparationMethod = "طريقة التحضير", Description = "وصف الوصفة", Price = 0, RatePercentage = 0, ShortDescription = "", Title = "خيار وجبن كوخ وخبز محمص" },
        };

        public static List<Tracking> GetListOfTracking() => new()
        {
            new Tracking { Id = "1", Iscomplete = true, Exercies_programId = "1", Order_DetailsId = "1" },
            new Tracking { Id = "2", Iscomplete = false, Exercies_programId = "2", Order_DetailsId = "1" },
        };

        public static List<Files> GetListFiles() => new()
        {
            // HealthyId يشير لسجل HealthyRecipe الموجود فعلاً في التحميل (65)
            new Files { Id = "1", Path = "/Images/HealthyRecipes/65.jpg", HealthyId = "65" },
            new Files { Id = "2", Path = "/Images/HealthyRecipes/img65.jpg", HealthyId = "65" },
        };

        public static List<MealPlans> GetListOfMealPlan() => new()
        {
            new MealPlans { Id = "1", Numsubscribers = 105, Length = 1, DietaryType = "اكلة اللحوم", MealType = "الإفطار والغداء والعشاء والوجبات الخفيفة", AvgRecipeTime = 13, Image = "/Images/MealPlan/1.jpg", BurnEstimate = "50-250" },
            new MealPlans { Id = "2", Numsubscribers = 105, Length = 1, DietaryType = "اكلة اللحوم", MealType = "الإفطار والغداء والعشاء والوجبات الخفيفة", AvgRecipeTime = 13, Image = "/Images/MealPlan/2.jpg", BurnEstimate = "50-250" },
        };

        public static List<Article> GetListOfArticle() => new()
        {
            new Article { Id = "140", Introduction = "تجربة", LikesNumber = 0, ViewsNumber = 0, CreatedDate = new DateTime(), CategoryId = "9", avgReading = 20, Image = "/images/articles/image_202.jpg", Title = "فوائد الكركم للجسم", Description = "وصف المقال" },
            new Article { Id = "141", Introduction = "تجربة", LikesNumber = 0, ViewsNumber = 0, CreatedDate = new DateTime(), CategoryId = "9", avgReading = 20, Image = "/images/articles/3005227.jpg", Title = "أنواع النحافة", Description = "وصف المقال" },
        };
    }
}
