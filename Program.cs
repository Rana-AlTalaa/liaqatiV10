using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add Services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConntection");
builder.Services.AddDbContext<LiaqatiDBContext>(options =>
    options.UseSqlServer(connectionString));
EmailSettings emailSetting = builder.Configuration.GetSection(nameof(EmailSettings)).Get<EmailSettings>() ?? new EmailSettings();
builder.Services.AddSingleton(emailSetting);
builder.Services.AddScoped<MyEmailService>();

// كاش الذاكرة: يُستخدم لمنع إعادة استخدام رمز 2FA نفسه (منع replay)
builder.Services.AddMemoryCache();

// سجل التدقيق الأمني لأحداث المصادقة (يحتاج HttpContext لمعرفة IP والمتصفح)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SecurityAuditService>();

builder.Services.AddControllers().AddJsonOptions(op =>
{
    op.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
var razorPagesBuilder = builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeAreaFolder("Admin", "/", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Users", Database.AdminPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Categories", Database.AdminPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Orders", Database.AdminPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Contacts", Database.AdminPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Achievements", Database.AdminPolicy);

    options.Conventions.AuthorizeAreaFolder("Admin", "/Dashboard", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Sales", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/SportPrograms", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/MealPlan", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/HealthyReicpe", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Articles", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Products", Database.ManagerPolicy);
    options.Conventions.AuthorizeAreaFolder("Admin", "/Consultations", Database.ManagerPolicy);

    options.Conventions.AllowAnonymousToFolder("/Articles");
    options.Conventions.AllowAnonymousToFolder("/orders");
    options.Conventions.AllowAnonymousToFolder("/ContactUs");
    options.Conventions.AllowAnonymousToFolder("/Consultations");
    options.Conventions.AllowAnonymousToFolder("/Exercises");
    options.Conventions.AllowAnonymousToFolder("/Experts");
    options.Conventions.AllowAnonymousToFolder("/HealthyRecipes");
    options.Conventions.AllowAnonymousToFolder("/Home");
    options.Conventions.AllowAnonymousToFolder("/Errors");
    options.Conventions.AllowAnonymousToFolder("/MealPlan");
    options.Conventions.AllowAnonymousToFolder("/Products");
    options.Conventions.AllowAnonymousToFolder("/SportProgram");
    options.Conventions.AllowAnonymousToFolder("/AboutUs");
    // الصفحة الرئيسية الموحدة: /Home/Index يخدَم أيضاً على المسار /
    options.Conventions.AddPageRoute("/Home/Index", "/");
    // إدارة الحساب تتطلب تسجيل الدخول. لا نضع AllowAnonymous على مجلد /Account كله
    // لأن AllowAnonymous يلغي Authorize على المجلد الفرعي فتُفتح صفحات Manage للزائر.
    // صفحات الدخول/التسجيل/الاستعادة عامة أصلاً (لا يوجد FallbackPolicy) ولها [AllowAnonymous].
    options.Conventions.AuthorizeAreaFolder("Identity", "/Account/Manage");
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Manage/Index", "/Identity/Account/Manage");
});

// ترجمة Razor وقت التشغيل في التطوير فقط — تُبطئ الاستجابة في الإنتاج
if (builder.Environment.IsDevelopment())
{
    razorPagesBuilder.AddRazorRuntimeCompilation();
}

// ضغط الاستجابات (Brotli ثم Gzip) — يصغّر HTML/CSS/JS/JSON بشكل كبير
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "image/svg+xml" });
});
builder.Services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// HSTS: يُلزم المتصفح باستخدام HTTPS لمدة سنة، ويُطبَّق فعلياً خارج بيئة التطوير فقط
builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
    options.Preload = true;
});

builder.Services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<LiaqatiDBContext>().AddDefaultTokenProviders();
builder.Services.Configure<IdentityOptions>((options =>
{

    //lockout options
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    //Password options
    // سياسة كلمة مرور أقوى: 10 أحرف على الأقل مع حروف كبيرة وصغيرة ورقم ورمز خاص
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 10;
    options.Password.RequiredUniqueChars = 4;
    //singIn options
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
    // Default User settings.
    //options.User.AllowedUserNameCharacters = "qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM1234567890@.ضصثقفغعهخحجدشسيبلاتنمكطئء ؤرلاىةوزظإآ";
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;

}));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Errors/403";
    options.Cookie.Name = "YourAppCookieName";
    // حماية كوكي المصادقة من القراءة عبر جافاسكريبت (XSS)
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    // توجيه غير المُصادقين لصفحة تسجيل الدخول لا صفحة خطأ
    options.LoginPath = "/Identity/Account/Login";
    options.SlidingExpiration = true;
    // استجابات الـ API تعيد 401/403 مباشرة بدل التحويل لصفحة HTML
    options.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
        ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    // في الإنتاج: كوكي المصادقة على HTTPS حصراً (لا نفعّله في التطوير حتى لا تتعطل المعاينة على HTTP)
    if (!builder.Environment.IsDevelopment())
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    }
});

// أمان: إعادة التحقق من SecurityStamp كل 5 دقائق، فتُلغى جلسات الأجهزة الأخرى بعد تعطيل الحساب أو تغيير كلمة المرور
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(5);
});
builder.Services.AddAuthorization(options =>
{

    options.AddPolicy(Database.ManagerPolicy,
        policy => policy.RequireAssertion(
            context => context.User.HasClaim(Database.Admin, "true") || context.User.HasClaim(Database.Expert, "true")));
    options.AddPolicy(Database.AdminPolicy,
        policy => policy.RequireAssertion(
            context => context.User.HasClaim(Database.Admin, "true")));
    options.AddPolicy(Database.ExpertPolicy,
            policy => policy.RequireAssertion(
                context =>
                context.User.HasClaim(Database.Expert, "true") ||
                context.User.HasClaim(Database.Admin, "true") ||
                context.User.HasClaim(c =>
                    (string.Equals(c.Type, "admin", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(c.Type, "manager", StringComparison.OrdinalIgnoreCase)) && c.Value == "true")));
    options.AddPolicy(Database.PerventDisabledPolicy,
           policy => policy.RequireAssertion(
               context =>
               !context.User.HasClaim("isdisabled", "true") &&
               !context.User.HasClaim(Database.Disabled, "true")));
    options.AddPolicy(Database.LoggedInPolicy,
       policy => policy.RequireAuthenticatedUser());
}
);

builder.Services.AddScoped<UnitOfWork>();
builder.Services.AddScoped<IRepoProgramExercies>();
builder.Services.AddScoped<IRepoProgram>();
builder.Services.AddScoped<IFormFileMang, RepoFile>();
builder.Services.AddScoped<IRepoMeal_Healthy>();
builder.Services.AddScoped<IRepoMealPlans>();
builder.Services.AddScoped<IRepoFiles>();
builder.Services.AddScoped<IRepoArticles>();
builder.Services.AddScoped<IRepoExercise>();
builder.Services.AddScoped<IRepoProducts>();
builder.Services.AddScoped<IRepoFavorite>();
builder.Services.AddScoped<IRepoFavorite_Servies>();
builder.Services.AddScoped<IRepoCoupon_redemption>();
builder.Services.AddScoped<IRepoCoupon>();
builder.Services.AddScoped<IRepoChat>();
builder.Services.AddScoped<IRepoChatUser>();
builder.Services.AddScoped<IRepoComments>();
builder.Services.AddScoped<IRepoComment_Servies>();
builder.Services.AddScoped<IRepoContactUs>();
builder.Services.AddScoped<IRepoCategory>();
builder.Services.AddScoped<IRepoAchievement>();
builder.Services.AddScoped<IRepoHealthyRecipe>();
builder.Services.AddScoped<IRepoOrder>();
builder.Services.AddScoped<IRepoOrder_Details>();
builder.Services.AddScoped<IRepoRate>();
builder.Services.AddScoped<IRepoService>();
builder.Services.AddScoped<IRepoUser>();
builder.Services.AddScoped<IRepoConsultation>();
builder.Services.AddScoped<IRepoCart>();
builder.Services.AddScoped<IRepoTraking>();
builder.Services.AddScoped<IRepoNotification>();
builder.Services.AddScoped<NotificationService>();

// حدّ معدل الطلبات (Rate Limiting) للصفحات الحساسة — لكل عنوان IP
// auth-login: محاولات دخول محدودة في الدقيقة | auth-sensitive: نسيت كلمة المرور وإعادة إرسال التأكيد
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "عدد المحاولات كبير جداً. انتظر دقيقة ثم حاول مرة أخرى.", cancellationToken);
    };
    options.AddPolicy("auth-login", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 20,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
    options.AddPolicy("auth-sensitive", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 6,
            Window = TimeSpan.FromMinutes(5),
            QueueLimit = 0
        }));
});

builder.Services.AddSwaggerGen();

// كاش المخرجات (Output Caching): الصفحات العامة تُخدَم من الذاكرة بدل إعادة تنفيذ الاستعلامات في كل طلب
// كاش المخرجات: لا نطبّق سياسة على كل الصفحات عنوةً. الصفحات التي تحتوي نماذج تحمل رمز
// antiforgery كانت تُخزَّن مؤقتاً، فتُخدَم نسخة فيها رمز قديم وبلا كوكي الحماية، فيفشل كل POST
// بالرمز 400 (الدخول والتحقق بخطوتين والتسجيل وغيرها)، كما قد تُخدَم صفحة مستخدم لمستخدم آخر.
// الصفحة التي تريد تخزينها تعلن ذلك صراحةً في الكود عبر .CacheOutput()
builder.Services.AddOutputCache();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 7;
    config.IsDismissable = true;
    config.Position = NotyfPosition.TopCenter;
    config.HasRippleEffect = true;

});

builder.Services.AddSignalR();

// تقييد سياسة CORS بنطاقات محددة في الإعدادات بدل AllowAnyOrigin المفتوح
var allowedCorsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfiguredOrigins", corsBuilder =>
    {
        if (allowedCorsOrigins.Length > 0)
        {
            corsBuilder.WithOrigins(allowedCorsOrigins)
                       .AllowAnyMethod()
                       .AllowAnyHeader()
                       .AllowCredentials();
        }
        else if (builder.Environment.IsDevelopment())
        {
            corsBuilder.WithOrigins("http://localhost:5214", "https://localhost:7189")
                       .AllowAnyMethod()
                       .AllowAnyHeader()
                       .AllowCredentials();
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1"); c.RoutePrefix = "api"; });
    app.UseMigrationsEndPoint();
}

app.Use(async (context, next) =>
{
    await next();
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        return;
    }

    if (context.Response.StatusCode == 404)
    {
        context.Request.Path = "/Errors/404";
        await next();
    }
    else if (context.Response.StatusCode == 401)
    {
        context.Request.Path = "/Errors/401";
        await next();
    }
    else if (context.Response.StatusCode == 403)
    {
        context.Request.Path = "/Errors/403";
        await next();
    }
});

// سياسة أمان المحتوى (CSP): تسمح فقط بالمصادر المستخدمة فعلياً في الموقع
// (شبكات CDN للأصول + Google Fonts)، وتمنع تحميل سكربتات أو إطارات أو نماذج من مصادر أخرى.
const string contentSecurityPolicy =
    "default-src 'self'; " +
    "base-uri 'self'; " +
    "object-src 'none'; " +
    "frame-ancestors 'self'; " +
    "form-action 'self'; " +
    "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://unpkg.com https://cdnjs.cloudflare.com https://cdn.tiny.cloud https://ajax.googleapis.com https://cpwebassets.codepen.io; " +
    "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://unpkg.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://stackpath.bootstrapcdn.com; " +
    "font-src 'self' data: https://fonts.gstatic.com https://cdn.jsdelivr.net https://unpkg.com https://stackpath.bootstrapcdn.com; " +
    "img-src 'self' data: blob: https:; " +
    "connect-src 'self' ws: wss: https://cdn.tiny.cloud; " +
    "media-src 'self' https:; " +
    "frame-src 'self' https://www.youtube.com https://player.vimeo.com";

// ترويسات أمان أساسية: منع التخمين في النوع، منع الإطار (Clickjacking)، وCSP
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Content-Security-Policy"] = contentSecurityPolicy;
    await next();
});

app.UseResponseCompression();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // سماح للمتصفح بحفظ الأصول الثابتة أسبوعًا بدل إعادة تنزيلها في كل زيارة
        ctx.Context.Response.Headers["Cache-Control"] = "public,max-age=604800";
    }
});

app.UseRouting();

// تفعيل حدّ معدل الطلبات قبل تنفيذ النهايات
app.UseRateLimiter();

app.UseOutputCache();

app.UseCors("ConfiguredOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.UseNotyf();

app.MapRazorPages().RequireAuthorization(new string[]
{
    Database.LoggedInPolicy, Database.PerventDisabledPolicy
});

app.MapControllers();
app.MapHub<liaqatiV10.Hubs.NotificationHub>("/notificationHub");

await SeedData.SeedAsync(app);
app.Run();
