# الدليل المعماري والتقني الشامل لمشروع «لياقتي» (`liaqatiV10`)

هذا المستند يقدّم دراسة معمارية وتفنية متكاملة لمشروع **liaqatiV10** مقسّمة إلى **8 أجزاء رئيسية** تغطي كل طبقة من طبقات النظام: بدءاً من التهيئة والأمان وقاعدة البيانات، مروراً بطبقة الخدمات والـ API، وانتهاءً بواجهات المستخدم ولوحة التحكم ونظام الهوية والواجهة الأمامية.

---

## نظرة معمارية شاملة

**«لياقتي»** منصة ويب عربية (`dir="rtl" lang="ar"`) في مجال اللياقة البدنية والتغذية الصحية والتجارة الإلكترونية المرتبطة بها، مبنية على **ASP.NET Core 10** بنمط يجمع بين **Razor Pages** للواجهات الخادومية و**Web API Controllers + Vanilla JS (`fetch`)** للتحميل والبحث والتصفية الديناميكية، مع **SQL Server + Entity Framework Core** و**ASP.NET Core Identity**.

```mermaid
flowchart TB
    Client["المتصفح / المستخدم<br/>Razor Views + wwwroot/jsapi/"] --> Pipeline["خط أنابيب ASP.NET Core<br/>CSP + Compression + RateLimiter + Auth"]
    Pipeline --> PublicPages["Pages/<br/>الواجهة العامة + ViewComponents"]
    Pipeline --> AdminPages["Areas/Admin/Pages/<br/>لوحة تحكم المدير والخبير"]
    Pipeline --> IdentityPages["Areas/Identity/Pages/<br/>الدخول، التسجيل، 2FA، إدارة الحساب"]
    Pipeline --> ApiControllers["Controllers/<br/>18 Web API Controller + Swagger"]
    Client -->|AJAX / fetch| ApiControllers

    PublicPages --> Repos["Services/Repositories/ (29 IRepo*)<br/>& Business Services"]
    AdminPages --> Repos
    ApiControllers --> Repos
    IdentityPages --> Identity["UserManager & SignInManager<br/>+ SecurityAuditService + TotpService"]

    Repos --> DB[("LiaqatiDBContext<br/>SQL Server / EF Core 10")]
    Identity --> DB
    Repos --> Files["wwwroot/ (صور وفيديوهات)<br/>ImageSharp Compression"]
    Repos --> Email["MyEmailService (MailKit)<br/>+ TempEmails/*.eml"]
```

---

## الجزء 1: التهيئة العامة وخط أنابيب الطلبات والأمان

### الملفات الأساسية
- [liaqatiV10.csproj](file:///C:/Users/user/Desktop/Folders/liaqatiV10/liaqatiV10.csproj)
- [Program.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Program.cs)
- [GlobelUsing.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/GlobelUsing.cs)
- [appsettings.json](file:///C:/Users/user/Desktop/Folders/liaqatiV10/appsettings.json)
- [appsettings.Development.json](file:///C:/Users/user/Desktop/Folders/liaqatiV10/appsettings.Development.json)
- [Properties/launchSettings.json](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Properties/launchSettings.json)

### 1.1 الاعتماديات والحزم (`liaqatiV10.csproj`)
يستهدف المشروع إطار العمل `net10.0` مع تفعيل `Nullable` و`ImplicitUsings`، ويعتمد على الحزم التالية:
- **قاعدة البيانات والهوية**: `Microsoft.EntityFrameworkCore`، `SqlServer`، `Relational`، `Design`، `Tools`، و`Microsoft.AspNetCore.Identity.EntityFrameworkCore` / `UI` (الإصدار `10.0.0`).
- **معالجة الصور**: `SixLabors.ImageSharp` (`3.1.12`) لضغط وتصغير الصور أثناء الرفع، مع كتم تحذيرات الحزمة `NU1902;NU1903` عبر `WarningsNotAsErrors` و`NoWarn`.
- **البريد والإشعارات والتوثيق**: `MailKit` (`4.18.1`)، `AspNetCoreHero.ToastNotification` (`2.0.0`)، و`Swashbuckle.AspNetCore` (`7.2.0`).
- **الترجمة أثناء التطوير**: `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` (`10.0.0`).
- يتم استبعاد `Data\Database.Original.Backup.cs` من البناء والاحتفاظ به كنسخة مرجعية فقط.

### 1.2 حاوية الخدمات (Dependency Injection) وإعدادات الهوية (`Program.cs`)
- **قاعدة البيانات والبريد**: ربط `LiaqatiDBContext` بسلسلة الاتصال `"DefaultConntection"` (تُقرأ في التطوير لـ LocalDB، وفي الإنتاج عبر `user-secrets`)، وقراءة `EmailSettings` كـ Singleton وتسجيل `MyEmailService`.
- **حماية الـ JSON**: تفعيل `ReferenceHandler.IgnoreCycles` في `AddControllers().AddJsonOptions(...)` لتفادي حلقات التنقل الدائرية عند إرجاع الكيانات المرتبطة.
- **الكاش والتدقيق**: تسجيل `AddMemoryCache()` (لمنع إعادة استخدام رموز 2FA)، و`AddHttpContextAccessor()` + `SecurityAuditService`.
- **سياسة الهوية (`IdentityOptions`)**:
  - **القفل التلقائي (Lockout)**: 5 محاولات فاشلة تؤدي لقفل الحساب لمدة 5 دقائق.
  - **كلمة المرور**: 10 أحرف على الأقل، 4 أحرف فريدة، مع اشتراط حرف كبير وصغير ورقم ورمز خاص.
  - **اسم المستخدم والبريد**: `RequireUniqueEmail = true` مع حصر `AllowedUserNameCharacters` بالأحرف الإنجليزية والأرقام و`-._@+`، دون إلزام `RequireConfirmedEmail` في الدخول.
  - **كوكي المصادقة والتحقق**: `HttpOnly = true`، مدة يوم مع `SlidingExpiration`، مسار الدخول `/Identity/Account/Login`، ومسار رفض الوصول `/Errors/403`، وفي غير التطوير يُفعَّل `CookieSecurePolicy.Always` و`SameSiteMode.Lax` و`SecurityStampValidatorOptions` كل 5 دقائق لإبطال الجلسات عند تعطيل الحساب أو تغيير كلمة المرور.

### 1.3 سياسات التفويض وقواعد Razor Pages
يطبّق `app.MapRazorPages().RequireAuthorization(...)` السياسة المزدوجة `LoggedInPolicy` + `PerventDisabledPolicy` افتراضياً على كل صفحات Razor، مع استثناءات صريحة (`AllowAnonymousToFolder`) لمجلدات العرض العام (`/Home`, `/Products`, `/SportProgram`, `/MealPlan`, `/HealthyRecipes`, `/Exercises`, `/Articles`, `/Experts`, `/Consultations`, `/ContactUs`, `/AboutUs`, `/Errors`, `/orders`) وتعيين `/Home/Index` كمسار جذر `/`.

أما سياسات `AddAuthorization` فهي:
- `Database.AdminPolicy` (`"AdminOnly"`): تتطلب `Claim(Database.Admin, "true")`.
- `"AdminPolicy"` (سلسلة نصية مستخدمة على `/Users`): تسمح بـ `Database.Admin == "true"` **أو** `Database.Expert == "true"` *(ملاحظة تقنية: تختلف عن `Database.AdminPolicy`)*.
- `Database.ManagerPolicy`: تسمح لـ `Admin` أو `Expert` بالدخول لمجلدات لوحة التحكم (`/Dashboard`, `/Sales`, `/SportPrograms`, `/MealPlan`, `/HealthyReicpe`, `/Articles`, `/Products`, `/Consultations`).
- `Database.PerventDisabledPolicy`: تمنع أي مستخدم يحمل `Claim("isdisabled", "true")`.
- `Database.LoggedInPolicy`: تتطلب مستخدماً مصادقاً.

### 1.4 خط أنابيب الطلبات (Middleware Pipeline)
1. **معالجة الأخطاء وSwagger**: في التطوير يُفعَّل Swagger على المسار `/api`؛ في الإنتاج `UseExceptionHandler("/Error")` و`UseHsts()` لسنة كاملة.
2. **إعادة توجيه رموز الحالة**: Middleware يعترض `404` و`401` و`403` ويعيد تمرير الطلب إلى `/Errors/404` و`/Errors/401` و`/Errors/403`.
3. **ترويسات الأمان وCSP**: إضافة `X-Content-Type-Options: nosniff`، `X-Frame-Options: SAMEORIGIN`، `Referrer-Policy`، وسياسة `Content-Security-Policy` محددة المصادر.
4. **الضغط والكاش**: `AddResponseCompression` (Brotli ثم Gzip)، وحفظ الأصول الثابتة `UseStaticFiles` في المتصفح لمدة أسبوع (`max-age=604800`).
5. **حد معدل الطلبات (`AddRateLimiter`)**:
   - `"auth-login"`: 20 طلباً في الدقيقة لكل IP (على صفحة تسجيل الدخول).
   - `"auth-sensitive"`: 6 طلبات كل 5 دقائق لكل IP (على التسجيل، نسيت كلمة المرور، وإعادة إرسال التأكيد)، وترجع `429 Too Many Requests` برسالة عربية.
6. **CORS والملفات الثابتة والمصادقة**: تفعيل CORS (`AllowAnyOrigin/Method/Header`)، ثم `UseAuthentication` -> `UseAuthorization` -> `UseNotyf` -> `MapRazorPages` -> `MapControllers`، وأخيراً تشغيل `await SeedData.SeedAsync(app)` قبل `app.Run()`.

---

## الجزء 2: طبقة البيانات وكيانات الدومين وبذر القاعدة

### الملفات الأساسية
- `Models/` (38 ملفاً)
- `Data/`: [LiaqatiDBContext.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Data/LiaqatiDBContext.cs)، [Database.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Data/Database.cs)، [SeedData.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Data/SeedData.cs)، [SeedingDataOnModelCreating.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Data/SeedingDataOnModelCreating.cs)، [SeedData.sql](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Data/SeedData.sql)، [IQueryableExtensions.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Data/IQueryableExtensions.cs)
- `Migrations/`: 6 ترحيلات تبدأ بـ `20261012182216_m1_static_seed.cs` وتنتهي بـ `20261110164740_33.cs` (منها إضافة `Address` للمستخدم و`IsRead` للإشعارات).

### 2.1 تصميم الكيانات وعلاقاتها (ERD)
ترث معظم الكيانات من [BaseEntity.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Models/BaseEntity.cs) الذي يوفّر `string? Id` (يُولّد يدوياً في التطبيق بدون `DatabaseGeneratedOption.Identity`) و`DateTime? CreatedDate`.
أهم نمط معماري في قاعدة البيانات هو **الكيان الأب المشترك `Service`** في [Services.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Models/Services.cs): حيث تشترك جداول `Product` و`MealPlans` و`SportsProgram` في نفس قيمة `Id` كـ Primary Key وForeign Key في علاقة **1-to-1** مضبوطة داخل `OnModelCreating` في `LiaqatiDBContext`:

```mermaid
erDiagram
    User ||--o{ Service : "ينشئ"
    User ||--o{ Order : "يشتري"
    User ||--o{ Consultation : "يسأل"
    User ||--o{ Replyconsultation : "يرد"
    User ||--o{ Notification : "يستلم"
    User ||--o{ CartItem : "يضيف للسلة"
    User ||--o{ Favorite : "يفضّل"
    User ||--o{ Achievement : "يملك"

    Category ||--o{ Service : "يصنّف"
    Category ||--o{ Article : "يصنّف"
    Category ||--o{ Consultation : "يصنّف"

    Service ||--|| Product : "Shared PK Id"
    Service ||--|| MealPlans : "Shared PK Id"
    Service ||--|| SportsProgram : "Shared PK Id"
    Service ||--o{ Order_Details : "يُباع في"
    Service ||--o{ Comment_Servies : "تقييمات"
    Service ||--o{ Files : "ملفات وصور"

    SportsProgram ||--o{ Exercies_program : "جدول أسبوعي"
    Exercise ||--o{ Exercies_program : "يتكرر في"
    Exercies_program ||--o{ Tracking : "تتبع إنجاز"
    Order_Details ||--o{ Tracking : "تتبع للمشترك"

    MealPlans ||--o{ Meal_Healthy : "جدول وجبات"
    HealthyRecipe ||--o{ Meal_Healthy : "يدخل في"
    HealthyRecipe ||--o{ Ingredent_Recipe : "مكونات"
    Ingredent ||--o{ Ingredent_Recipe : "عنصر"
    HealthyRecipe ||--o{ Rate : "تقييم نجوم"
    Exercise ||--o{ Rate : "تقييم نجوم"

    Order ||--o{ Order_Details : "تفاصيل"
    Order_Details ||--o| Rate : "تقييم"
    Order_Details ||--o{ Coupon_redemption : "خصم"
    Coupon ||--o{ Coupon_redemption : "استخدام"
    Consultation ||--o{ Replyconsultation : "ردود"
    Article ||--o{ Comments : "تعليقات"
```

### 2.2 جرد مجموعات الكيانات (`Models/`)
| المجموعة | الكيانات (`Models/*.cs`) | الوصف والدور |
|---|---|---|
| **الهوية والمستخدم** | `User`, `Achievement`, `ChangePassWord` | يرث `User` من `IdentityUser` ويضيف الاسم، الوزن، الطول، الجنس، التخصص، سنوات الخبرة، روابط التواصل الاجتماعي، العنوان، وحالة النشاط `Active`. |
| **الخدمات والمتجر** | `Service`, `Product`, `CartItem`, `Order`, `Order_Details`, `Coupon`, `Coupon_redemption` | `Service` يحمل العنوان، الوصف، السعر، التصنيف، نسبة التقييم، وحالتَي `IsFeatured`/`IsAvailable`. `Product` يضيف `ImgUrl` و`Discount`. |
| **الرياضة والتتبع** | `SportsProgram`, `Exercise`, `Exercies_program`, `Tracking`, `Event` | ربط التمارين بالبرامج حسب `Week` و`Day`، وتتبع إنجاز المشترك عبر `Tracking` (مرتبط بـ `Order_Details` و`Exercies_program`). |
| **التغذية والوصفات** | `MealPlans`, `HealthyRecipe`, `Meal_Healthy`, `Ingredent`, `Ingredent_Recipe`, `Tracking_MealPlan` | خطط وجبات مرتبطة بوصفات صحية (`Meal_Healthy` بدون وراثة `BaseEntity`)، مع السعرات والبروتين والكربوهيدرات وتعدادات `DietaryTypeStatus` و`MealTypeTypeStatus` داخل `HealthyRecipe.cs`. |
| **المحتوى والتفاعل** | `Article`, `Comments`, `Comment_Servies`, `Rate`, `Favorite`, `Favorite_Servies`, `Files` | مقالات، تعليقات المقالات والخدمات، تقييمات النجوم (`1..5`)، مفضلة موحدة (`ServicesId`, `HealthyRecipeId`, `ExerciseId`, `ArticleId`)، وجدول ملفات للصور المرفوعة. |
| **الاستشارات والرسائل** | `Consultation`, `Replyconsultation`, `Notification`, `ContactUs`, `Chat`, `ChatUser`, `Message` | استشارات مع ردودها، إشعارات المستخدمين (`IsRead`), رسائل تواصل معنا، ونماذج محادثات ثنائية. |

### 2.3 استراتيجية بذر البيانات (`Data/`)
1. **البذر الثابت (`SeedingDataOnModelCreating.cs` + `Database.cs`)**: يزرع صفين ثابتين لكل جدول رئيسي (والمستخدم التجريبي `Id = "1"` بقيم `SecurityStamp`/`ConcurrencyStamp` حرفية ثابتة) لضمان عدم تغيّر الـ EF Model مع كل عملية بناء وتفادي `PendingModelChangesWarning`.
2. **البيانات الحقيقية الكاملة (`Data/SeedData.sql`)**: يحتوي على البيانات الموسعة (التصنيفات، الخدمات، 21 منتجاً، البرامج، 10 تمارين، الوصفات، المقالات) ويُنفَّذ يدوياً على SQL Server بعد إنشاء القاعدة.
3. **البذر التشغيلي (`SeedData.cs`)**: ينشئ حساب المدير `admin@website.com` و13 حساب خبير (`Expert1`..`Expert13`) والمستخدم التجريبي `user@example.com` باستخدام `Seed:Password` و`Seed:AdminPassword` من الإعدادات (ويتخطى الإنشاء بأمان إذا لم تُضبط في الإنتاج).

---

## الجزء 3: نماذج العرض ومعاملات البحث والترقيم

### الملفات الأساسية
- `ViewModels/` (45 ملفاً)
- `Enums/`: [Traget.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Enums/Traget.cs) (`Target { MealPlan, HealthyRecipe, SportProgram, Article, Product }`) و[Enum.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Models/Enum.cs) (`Gender { Female, Male }`).

### 3.1 منظومة البحث والترقيم (`QueryParameters` & `QueryPageResult<T>`)
- **[QueryParameters.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/ViewModels/QueryParameters.cs)**: الكلاس الأساس للترقيم والفرز (`CurPage = 1`، `Size` بحد أقصى 20 وافتراضي 6، `SortBy = "Id"`، `SortOrder = "asc"`).
- **13 كلاس معاملات مشتق**: `ProductQueryParamters`, `SportProgramQueryParamters`, `MealPlansQueryParamters`, `HealthyRecipeQueryParamters`, `ExerciseQueryParamters`, `ArticlesQueryParamters`, `ConsultationQueryParamters`, `CategoriesQueryParamters`, `OrdersQueryParamters`, `OrdersDetailsQueryParamters`, `UserQueryParamters`, `ExpertQueryParamters`, `FavoritesQueryParamters`.
- **[QueryPageResult.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/ViewModels/QueryPageResult.cs)**: يعيد `TotalCount`, `TotalPages`, `FirstRowOnPage`, `LastRowOnPage`, `PreviousPage`, `NextPage`, `ListOfSelectedFilters` (`List<AppliedFilters>`), و`IQueryable<T> ListOfData`.
- **نتائج ذات عدادات جانبية (Faceted Counters)**: ترث `SportProgramQueryPageResult`, `MealPlanQueryPageResult`, `ExerciseQueryPageResult`, `HealthyRecipeQueryPageResult` من `QueryPageResult<T>` وتضيف قوائم عدادات مثل `BodyfocusCounters`, `TraningTypeCounters`, `DifficultyCounters`, `EquipmentCounters`, `MealTypeCounters`, `DietaryTypeCounters`, `ProgramLengthCounters` لملء أرقام المرشحات الجانبية في الواجهة.

### 3.2 نماذج البطاقات والإدخال والإحصائيات
- **نماذج العرض المفلطحة (`*VM`)**: `ProductVM`, `SportProgramVM`, `MealPlanVM` (في `MealPlanVM .cs`), `ExerciseVM`, `VmHealthyRecipe`, `VmArticles`, `VmConsultation`, `ExpertsViewModel` — تجمع بيانات `Service` والكيان الفرعي واسم التصنيف وحالة المفضلة `IsFavorite` (`0` زائر، `1` غير مفضّل، `2` مفضّل).
- **نماذج النماذج والجدولة**: `VmProduct`, `VmMealPlan`, `VmSportProgram`, `VmProgamExercies`, `vmMeal_Healthy`, `VmExerciesProgramDetails`, `VmMealsProgramDetails`, `VmCheckBox`, `ServiceCommentsVM`, `ArticleCommentsVM`.
- **نماذج لوحة التحكم والإشعارات والقوائم**: `VMLiaqatiStatistic`, `VMMostSoughtProducts`, `LastOrdersViewModel`, `VMListNotification` (`Today`, `yesterday`, `Other`), `Menu` & `PageLink`.

---

## الجزء 4: طبقة المستودعات ووحدة العمل والخدمات المساعدة

### الملفات الأساسية
- `Services/IRepository.cs`، `Services/UnitOfWork/` ([UnitOfWork.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/UnitOfWork/UnitOfWork.cs), [GenericRepository.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/UnitOfWork/GenericRepository.cs))
- `Services/Repositories/` (29 كلاس `IRepo*`)
- الخدمات المساعدة والأمنية في `Services/` و`Services/CustomValidationAttribute/`.

### 4.1 نمط المستودعات (`UnitOfWork` مقابل `IRepo*`)
يوجد مساران في المشروع:
1. **`UnitOfWork` + `GenericRepository<TEntity>`**: يوفّر 23 خاصية `GenericRepository<T>` متزامنة (`Get`, `GetByID`, `Insert`, `Delete`, `Update`) مع `Save()`.
2. **المستودعات المتخصصة (`Services/Repositories/IRepo*.cs`)**: رغم التسمية التي تبدأ بـ `IRepo`، فهي **كلاسات تنفيذية فعلية (Concrete Classes)** مسجّلة كـ `Scoped` في `Program.cs` وتُحقن مباشرة في الصفحات والـ Controllers:
   - مستودعات CRUD مباشرة: `IRepoAchievement`, `IRepoChat`, `IRepoChatUser`, `IRepoContactUs`, `IRepoCoupon`, `IRepoCoupon_redemption`, `IRepoFavorite_Servies`, `IRepoRate`, `IRepoService`, `IRepoTraking`.
   - مستودعات استعلام وبحث ومنطق أعمال:
     - [IRepoProducts.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoProducts.cs) (`SearchProduct`, `SearchProductVM`).
     - [IRepoProgram.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoProgram.cs) (`SearchSportsProgram` مع فحص `IsFavorite` و`IsPay` عبر `IRepoOrder_Details` والعدادات).
     - [IRepoMealPlans.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoMealPlans.cs)، [IRepoHealthyRecipe.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoHealthyRecipe.cs)، `IRepoExercise.cs`، `IRepoArticles.cs`.
     - [IRepoCart.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoCart.cs) (`AddToCart`, `RemoveItem`, `RemoveItemFromCart`, `GetCartItemCount`, `RemoveAllItem`, `GetCartItems`).
     - [IRepoConsultation.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoConsultation.cs) (الاستشارات والردود و`GetUserConsultationsAsync`).
     - [IRepoComment_Servies.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoComment_Servies.cs) (`AddCommentAndRecalcRateAsync` لإعادة حساب متوسط تقييم `Service.RatePercentage`).
     - [IRepoUser.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoUser.cs) (`GetAllTrainerAsync`, `GetTopInRoleAsync`, `SearchUser`, `SearchExperts`).
     - [IRepoFavorite.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/Repositories/IRepoFavorite.cs) (الحذف والبحث حسب نوع الكيان).

> [!NOTE]
> **ملاحظات كودية فعلية في المستودعات**:
> - في `IRepoHealthyRecipe.SearchHealty` (الأسطر 227–264)، حالتا `"asc"` و`"desc"` تستدعيان `OrderByDescending` في الحالتين.
> - في `IRepoMealPlans.SearchMealPlan` (السطر 316)، تُمرَّر `ListOfData = MealPlans` قبل الترقيم بدلاً من `queryPageResult.ListOfData`.
> - في `IRepoCart.GetCartItemCount` (السطر 94)، الشرط `if (!string.IsNullOrEmpty(userId))` يعيد استبدال `userId` بـ `GetUserId()` ولا يُنفَّذ إذا مُرّر نص فارغ `""`.

### 4.2 الخدمات المساعدة والأمنية (`Services/`)
- **[CommonMethods.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/CommonMethods.cs)**: توليد `Guid`، تنسيق التاريخ العربي (`ar-AE`)، وتنفيذ الترقيم `GetPageResult<T>`.
- **[IFileMang.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/IFileMang.cs) (`RepoFile`)**: يتحقق من الامتداد والـ MIME Type والحجم (حتى 10 MB)، ينظف اسم الملف ضد Path Traversal، ويستخدم `SixLabors.ImageSharp` لتقليص الصور التي تتجاوز `1920px` وحفظها كـ PNG بأعلى ضغط أو JPEG بجودة `82` (مع ترك `.gif` و`.svg` كما هي).
- **[MyEmailService.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/MyEmailService.cs) & [EmailContent.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/EmailContent.cs)**: يبني رسالة HTML عربية معقّمة عبر `HtmlEncoder`، يحفظ نسخة `.eml` احتياطية في `TempEmails/`، ويرسل عبر MailKit مع فرض `Tls12 | Tls13` عند تفعيل SSL، ويسجل الفشل في `ILogger` دون إسقاط طلب المستخدم.
- **[NotificationService.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/NotificationService.cs)**: ينشئ إشعارات لمستخدم محدد أو لكل المدراء (`Database.Admin == "true"`)، يحسب غير المقروء، ويعلم الكل كمقروء عبر `ExecuteUpdateAsync` *(ملاحظة: دالة `LatestAsync(userId, count)` تتحقق من `count >= 1` لكنها لا تطبق `.Take(count)` في الاستعلام)*.
- **[SecurityAuditService.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/SecurityAuditService.cs)**: يكتب أحداث المصادقة الحساسة مع إخفاء جزء من البريد (`MaskEmail`) والـ IP وUser-Agent في `ILogger` وفي ملف يومي `Logs/security-audit-yyyy-MM-dd.log`.
- **[TotpService.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/TotpService.cs)**: تنفيذ RFC 6238 (SHA-1, 6 أرقام, خطوة 30 ثانية) لإيجاد `step` المطابق وكشف إعادة استخدام الرمز.
- **[DisposableEmailDomains.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Services/DisposableEmailDomains.cs)**: حظر 20 نطاق بريد مؤقت ونطاقاتها الفرعية أثناء التسجيل.
- **سمات التحقق المخصصة (`Services/CustomValidationAttribute/`)**: `AllowedExtensions`, `AllowedExtensionsMulti`, `FilesMaxSize`, `FilesMaxSizeMulti`.

---

## الجزء 5: واجهات برمجة التطبيقات (Web API) وSignalR

### الملفات الأساسية
- `Controllers/` (18 ملف Controller)
- [Hubs/NotificationHub.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Hubs/NotificationHub.cs)
- [ApiTestTool/Articles.http](file:///C:/Users/user/Desktop/Folders/liaqatiV10/ApiTestTool/Articles.http)

### 5.1 تصنيف وحدات التحكم (`Controllers/`)
جميع الوحدات تستخدم المسار الأساسي `api/[controller]`:

| المجموعة | وحدات التحكم (`Controllers/*.cs`) | أهم الوظائف ونقاط النهاية |
|---|---|---|
| **البحث والتصفية والمفضلة (واجهات المستخدم)** | `ProductApiController`, `SportsProgramApiController`, `MealPlanApiController`, `HealthyApiController`, `ExerciseApiController`, `ArticlesApiController`, `ConsultationsApiController`, `UserApiController` | نقاط `POST` للبحث المرقّم (`SearchForProduct`, `SearchForSportsProgram`, `search`, `searchforHealty`, `searchforExercise`, `searchforCons`, `searchforExperts`)، ونقاط `GET` لتبديل المفضلة وتحديث تتبع التمرين `UpdateTraking/{id}`. |
| **السلة والمفضلة العامة** | `CartApiController`, `FavoritesApiController` | `AddToCart/{id}`، `CountCart`، و`AddFavorites/{id}`. |
| **جدولة البرامج والوجبات** | `ProgramExerciesController`, `MealhealthyController` | استرجاع وإضافة التمارين أو الوجبات لأيام وأسابيع البرنامج (`AddProgramExercies`, `AddMealhealthy`, `CountExersie`). |
| **عمليات CRUD عامة** | `CategoriesApiController`, `CommentApiController`, `IngredentApiController`, `OrderApiController`, `RateApiController` | استعلام وإضافة وتعديل وحذف للتصنيفات والتعليقات والمكونات والطلبات والتقييمات. |
| **الإشعارات (محمية بالكامل)** | `NotificationApiController` | مزوّدة بـ `[Authorize]` وتحقق ملكية `UserId` أو `Database.Admin`؛ توفّر `BellData` لجرس الإشعارات (غير المقروء + آخر الإشعارات + `pendingConsultations` للخبير) و`MarkAllRead`. |

> [!WARNING]
> **فجوة صلاحيات مهمّة في الـ API**: باستثناء [NotificationApiController.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Controllers/NotificationApiController.cs)، لا تحمل الـ 17 وحدة تحكم الأخرى سمة `[Authorize]` على مستوى الكلاس أو دوال التعديل/الحذف (`POST`/`PUT`/`DELETE`). كما أن [NotificationHub.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Hubs/NotificationHub.cs) معرّف كـ `Hub` فارغ بدون تسجيل `MapHub` في `Program.cs` (حيث يعتمد الجرس حالياً على Polling كل 60 ثانية عبر `BellData`).

---

## الجزء 6: واجهة المستخدم العامة ومكوّنات العرض

### الملفات الأساسية
- `Pages/` (بجميع المجلدات الفرعية و`Pages/Shared/`)
- `Components/` (9 `ViewComponents`)

### 6.1 القوالب المشتركة ومكوّنات العرض
- **القالب الرئيسي [\_Layout.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Shared/_Layout.cshtml)**: يحمّل Bootstrap RTL وملفات `brand.css`/`identity.css`/`index.css`، ويعرض [DesktopNav.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Shared/DesktopNav.cshtml) و[MobileNav.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Shared/MobileNav.cshtml) و`Footer.cshtml`، ويستدعي `CountCart()` عند التحميل.
- **مكوّنات العرض (`Components/`)**:
  - `AnotherProductsViewComponent`: منتجات مقترحة حسب التصنيف.
  - `GenericComponentHealthyRecipesViewComponent` و`GenericComponentProductViewComponent`: عرض أحدث/أعلى تقييماً/المميزة (`flag = 0, 1, 2`).
  - `MostViewedArticlesViewComponent`، `MostViewedConsultationViewComponent`، `MostViewedHealthyRecipesViewComponent`، `LastestConsultationViewComponent`، `MealPlansViewComponent`، `SportsProgramsViewComponent`.

### 6.2 مسارات المستخدم الرئيسية (`Pages/`)
1. **الرئيسية (`Pages/Home/Index.cshtml.cs`)**: تعرض أحدث 3 مقالات و3 خبراء نشطين (`Database.Expert == "true"`) ومحتوى التعريف بالمنصة.
2. **الكتالوج والتصفية (`Products`, `SportProgram`, `MealPlan`, `HealthyRecipes`, `Exercises`, `Experts`)**: صفحات الـ `Index` تجهّز قوائم الفلاتر والفرز من السيرفر، بينما تتولى سكربتات `wwwroot/jsapi/` جلب النتائج والترقيم من الـ API.
3. **صفحات التفاصيل والتقييم (`ProductDetails`, `ProgramDetails`, `MealPlanDetails`, `HealthyRecipesDetiles`, `ExercisesDetiles`, `ArticleDetail`)**:
   - خدمات المتجر والبرامج والوجبات تستخدم الجزئية `_ServiceComments.cshtml` لإضافة تعليق وتقييم بالنجوم وإعادة حساب `RatePercentage`.
   - الوصفات والتمارين تضيف سجلات `Rate` مباشرة.
4. **الاشتراك والتتبع (`SportProgram/Index`, `SportProgram/ToDaycshtml`, `SportProgram/Clender`, `Calender/Calender`)**:
   - تمرير `?id=...` إلى `SportProgram/Index` ينشئ طلباً جديداً للبرنامج ويرسل إشعاراً للمشتري والإدارة.
   - `ToDaycshtml` يحسب رقم الأسبوع واليوم وينشئ صفوف `Tracking` للمشترك؛ بينما [Calender.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Pages/Calender/Calender.cshtml.cs) يستخدم معرّف برنامج ثابت (`7ff237a7-96df-4bed-b5d9-78ad69ae6ba3`) ويعيد قائمة فارغة إن لم يوجد.
5. **السلة والطلبات والمفضلة (`Cart/Cart`, `Orders/Index`, `Favorites/Index`, `Favorites/Create`)**:
   - `Cart.cshtml.cs` يدير زيادة/نقصان/حذف العناصر، تحديث عنوان المستخدم، وإنشاء الطلبات (`Order` + `Order_Details`) مع تفريغ السلة وإرسال الإشعارات.
6. **الاستشارات والإشعارات والتواصل (`Consultations/*`, `Notifications/Index`, `ContactUs/Index`, `AboutUs/Index`, `Errors/*`)**:
   - طرح استشارة في `Consultations/Index`، متابعة استشاراتي في `MyConsultations`، والرد عبر `Replyconsultation/{id}` (مع عداد مشاهدات وبريد وإشعار داخلي).
   - `Notifications/Index` يعرض إشعارات صاحب الجلسة فقط مصنّفة (`Today`, `yesterday`, `Other`) مع زر «تعليم الكل كمقروء».

---

## الجزء 7: لوحة تحكم الإدارة والخبراء (`Areas/Admin/`)

### الملفات الأساسية
- `Areas/Admin/Pages/Shared/`: [\_Layout.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Shared/_Layout.cshtml)، [\_Expertsidebar.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Shared/_Expertsidebar.cshtml)، [\_sidebar.cshtml](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Shared/_sidebar.cshtml)
- 15 مجلد ميزات: `Dashboard`, `Users`, `Categories`, `Products`, `Orders`, `Sales`, `SportPrograms`, `Exercises`, `MealPlan`, `HealthyReicpe`, `Articles`, `Consultations`, `Replyconsultations`, `Achievements`, `Contacts`.

### 7.1 القالب الجانبي وجرس الإشعارات
- يعتمد `Areas/Admin/Pages/Shared/_Layout.cshtml` على قالب Viho RTL ويعرض اسم وصورة وتخصص المستخدم من الـ Claims، ويدمج جزئية `_Expertsidebar.cshtml` التي تخفي روابط **المستخدمين** و**الأصناف** عن غير `Admin`.
- يحتوي القالب على سكربت يستدعي `/api/NotificationApi/BellData` كل 60 ثانية لعرض الإشعارات غير المقروءة والاستشارات المنتظرة للرد (مع تعقيم النص عبر `textContent`).

### 7.2 عزل البيانات بين المدير (`Admin`) والخبير (`Expert`)
- **لوحة التحكم ([Dashboard/Index.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Dashboard/Index.cshtml.cs))**:
  - **المدير (`ISAdmin`)**: يحصل على إحصائيات كاملة لكل الجداول والمستخدمين والخبراء وإجمالي الإيرادات وآخر 5 طلبات ورسوم الإيرادات (أسبوع / 12 شهر / كل السنوات) وأعلى 5 خدمات.
  - **الخبير**: تُرشَّح جميع العدادات والإيرادات والمبيعات والرسوم البيانية على خدماته فقط (`Service.UserId == userid`)، وتُضاف له أقسام خاصة: **طابور الاستشارات بانتظار الرد** (`TrainingConsultations` مع متوسط زمن الرد)، **آخر المشتركين** (`LatestSubscribers`)، **مقارنة إيراد الشهر الحالي بالسابق** (`RevenueMonthly`)، **توزيع الإيراد حسب نوع الخدمة** (`RevenueByType`)، و**صحة المحتوى** (`ContentHealth`: خدمات غير متاحة أو منخفضة التقييم `< 50`).
- **إدارة المحتوى والمبيعات**: صفحات الفهرسة في `Products`, `Sales`, `SportPrograms`, `MealPlan`, `HealthyReicpe`, `Articles` تقيّد الاستعلام تلقائياً بـ `UserId` عندما يحمل المستخدم Claim الخبير؛ وصفحات الإنشاء تسجّل `UserId` للمنشئ الحالي.
- **إدارة المستخدمين والصلاحيات ([Users/Index.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Users/Index.cshtml.cs) & [ManageUserCalims.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Admin/Pages/Users/ManageUserCalims.cshtml.cs))**: بحث وفرز للمستخدمين وإضافة/تعديل/حذف الـ Claims (`Admin`, `Expert`, `User`, `Disabled`).

---

## الجزء 8: نظام الهوية والمصادقة + الواجهة الأمامية (`Areas/Identity/` & `wwwroot/`)

### الملفات الأساسية
- `Areas/Identity/Pages/Account/` و`Areas/Identity/Pages/Account/Manage/`
- `wwwroot/jsapi/` (20 ملفاً)، `wwwroot/JavaScript/` (6 ملفات)، `wwwroot/css/`.

### 8.1 تدفق المصادقة والأمان (`Areas/Identity/`)
```mermaid
sequenceDiagram
    participant U as المستخدم
    participant L as Login / SignUp
    participant T as LoginWith2fa
    participant A as SecurityAuditService
    participant M as IMemoryCache

    U->>L: إرسال البريد وكلمة المرور (Rate Limited)
    L->>L: PasswordSignInAsync(lockoutOnFailure: true)
    alt يتطلب 2FA
        L-->>U: تحويل إلى /Identity/Account/LoginWith2fa
        U->>T: إرسال رمز TOTP أو رمز استرداد
        T->>T: TotpService.FindMatchingStep(key, code)
        T->>M: فحص هل استُخدم نفس step خلال 5 دقائق؟
        alt رمز مُعاد (Replay)
            T->>A: Write("Login2fa", "Fail", "code-replay")
            T-->>U: رفض الرمز وطلب انتظار الرمز التالي
        else رمز سليم
            T->>M: حفظ step في الكاش لمنع التكرار
            T->>A: Write("Login2fa", "Success")
            T-->>U: دخول ناجح وإعادة توجيه محلي آمن
        end
    else نجاح مباشر
        L->>A: Write("Login", "Success")
        L-->>U: تحويل عبر SafeReturnUrl()
    end
```

أبرز تفاصيل صفحات الهوية:
- **التسجيل (`SignUp.cshtml.cs`)**: يتحقق من قوة كلمة المرور (10+ أحرف)، يمنع النطاقات المؤقتة (`DisposableEmailDomains`)، يمنع كشف الحسابات المسجلة (يرسل تنبيهاً لصاحب البريد ويعيد نفس صفحة `RegisterConfirmation`)، يمنح `Claim("UserType", "Client")` فقط، ويرسل رابط تأكيد مشفراً بـ Base64Url.
- **الدخول واستعادة كلمة المرور (`Login`, `ForgotPassword`, `ResetPassword`, `ResendEmailConfirmation`, `Logout`)**: حماية من Open Redirect عبر `Url.IsLocalUrl`، رسائل خطأ موحدة، وتسجيل تدقيق كامل.
- **إدارة الحساب (`Account/Manage/*`)**:
  - [Index.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Identity/Pages/Account/Manage/Index.cshtml.cs): تعديل البيانات الشخصية وفحص `ConcurrencyStamp`؛ وللخبراء تعديل التخصص وسنوات الخبرة والروابط (مقيدة بـ `http`/`https`) وصورة الملف الشخصي (بفحص البصمة `IsRealImageAsync` وحجم 4 MB) مع تحديث Claims الجلسة.
  - [TwoFactorAuthentication.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Identity/Pages/Account/Manage/TwoFactorAuthentication.cshtml.cs): توليد مفتاح TOTP ورمز QR، توليد 10 رموز استرداد، واشتراط كلمة المرور الحالية لتعطيل 2FA أو إعادة تعيين المفتاح.
  - [ChangePassword.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Identity/Pages/Account/Manage/ChangePassword.cshtml.cs) و`Email.cshtml.cs` و`ConfirmEmailChange.cshtml.cs`.
  - [PersonalData.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Identity/Pages/Account/Manage/PersonalData.cshtml.cs) & [DeletePersonalData.cshtml.cs](file:///C:/Users/user/Desktop/Folders/liaqatiV10/Areas/Identity/Pages/Account/Manage/DeletePersonalData.cshtml.cs): تصدير JSON للبيانات الشخصية (`no-store`)، وتعطيل/تجهيل الحساب عند الحذف مع إزالة كلمة المرور والـ Claims الشخصية وإضافة `isdisabled = true` وتحديث `SecurityStamp`.

### 8.2 طبقة الواجهة الأمامية التفاعلية (`wwwroot/jsapi/` و`wwwroot/css/`)
تنقسم ملفات `wwwroot/jsapi/` إلى نمط موحد من زوجين لكل كيان:
1. **ملف النموذج (`*Model.js`)**: يتواصل مع Web API عبر `fetch` (مثل `ProductsModel.js`, `ProgramModel.js`, `MealPlanModel.js`, `HealthyRecipeModel.js`, `ConsultationsModel.js`, `UserModel.js`, `ArticlesModel.js`).
2. **ملف التطبيق (`*ModelApp.js`)**: يربط عناصر DOM (البحث، القوائم المنسدلة، صناديق الاختيار)، يعرض بطاقات التحميل الهيكلية (`RenderSkeletonCards`)، يبني البطاقات، يستدعي [Pagination.js](file:///C:/Users/user/Desktop/Folders/liaqatiV10/wwwroot/jsapi/Pagination.js) لبناء أزرار الصفحات، ويتعامل مع حالة الانقطاع عن الإنترنت (`online`/`offline`).
3. **سكربتات الجدولة الإدارية (`ProgramExcercies.js`, `MealHealthy.js`)**: تربط نماذج إضافة التمارين والوصفات للأيام والأسابيع مع `ProgramExerciesController` و`MealhealthyController`.
4. **ملفات التنسيق المخصصة (`wwwroot/css/`)**: أبرزها `brand.css`, `identity.css`, `landing.css`, `spacing-tighten.css`, `Favaretes.css`, `tabs.css`, `site.css`، إلى جانب أصول قالب المستخدم في `wwwroot/User/` وقالب لوحة التحكم في `wwwroot/assets/`.

> [!NOTE]
> **ملاحظات كودية في الواجهة الأمامية**:
> - في `ProductsModel.js`، تم تعريف الدالة `AddFavoritesToProduct` مرتين، وفي `ProductsModelApp.js` (الأسطر 408 و419) توجد `if (IsAdd = "true")` (إسناد `=` بدل مقارنة `===`).
> - في `ProductsModelApp.js` (الأسطر 40–47)، القيمتان `MaxRatePercentage` و`MinRatePercentage` تعكسان اتجاه الفرز (`asc` للأعلى و`desc` للأقل).
