namespace liaqatiV10.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(IApplicationBuilder applicationBuilder)
        {
            using var scope = applicationBuilder.ApplicationServices.CreateScope();
            UserManager<User>? userManager = scope.ServiceProvider.GetService<UserManager<User>>();

            IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            ILogger logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");

            if (userManager != null)
            {
                await SeedUsers(userManager, configuration, logger);
            }
        }

        private static async Task SeedUsers(UserManager<User> userManager, IConfiguration configuration, ILogger logger)
        {
            // لا كلمات مرور ثابتة في الكود: تُقرأ من Seed:Password / Seed:AdminPassword
            string? seedPassword = configuration["Seed:Password"];
            if (string.IsNullOrWhiteSpace(seedPassword))
            {
                logger.LogWarning("لم تُضبط كلمة مرور البيانات الأولية (Seed:Password) — تم تخطي إنشاء حسابات seed.");
                return;
            }

            string? adminPassword = configuration["Seed:AdminPassword"];
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                adminPassword = seedPassword;
            }

            await EnsureSeedUserAsync(userManager, logger,
                email: "admin@website.com", password: adminPassword,
                fname: "مدير", lname: "لياقتي", specialization: "إدارة لياقتي",
                photo: "/Images/Experts/m7.png", roleClaimType: Database.Admin);

            var experts = new (string Email, string Fname, string Lname, string Specialization, string Photo)[]
            {
                ("mohammed.sal2003@gmail.com", "محمد", "سلامة", "مدرب لياقة", "/Images/Experts/m2.jpg"),
                ("expert2@website.com", "خالد", "ياسين", "مدرب لياقة", "/Images/Experts/m1.png"),
                ("expert3@website.com", "عمر", "حمد", "مدرب قوة", "/Images/Experts/m3.jpg"),
                ("expert4@website.com", "ياسر", "احمد", "مدرب كارديو", "/Images/Experts/m4.jpg"),
                ("expert5@website.com", "حمزة", "ياسر", "مدرب لياقة", "/Images/Experts/m5.png"),
                ("expert6@website.com", "ابراهيم", "رامي", "اخصائي تغذية", "/Images/Experts/m6.png"),
                ("expert7@website.com", "يسرا", "مهدي", "مدرب كارديو", "/Images/Experts/w1.jpg"),
                ("expert8@website.com", "ملك", "ابو رامي", "مدرب لياقة", "/Images/Experts/w2.jpg"),
                ("expert9@website.com", "ملك", "الطيبي", "مدرب قوة", "/Images/Experts/w3.png"),
                ("expert10@website.com", "ريهام", "البردويل", "مدرب كارديو", "/Images/Experts/w4.jpg"),
                ("expert11@website.com", "فرح", "الحلبي", "اخصائي تغذية", "/Images/Experts/w5.jpg"),
                ("expert12@website.com", "ندئ", "محسن", "اخصائي تغذية", "/Images/Experts/womanDefault.jfif"),
                ("expert13@website.com", "عبيدة", "احمد", "مدرب لياقة", "/Images/Experts/ManDefault.jfif"),
            };

            foreach (var expert in experts)
            {
                await EnsureSeedUserAsync(userManager, logger,
                    email: expert.Email, password: seedPassword,
                    fname: expert.Fname, lname: expert.Lname,
                    specialization: expert.Specialization, photo: expert.Photo,
                    roleClaimType: Database.Expert);
            }

            if (await userManager.FindByEmailAsync("user@example.com") == null)
            {
                var demoUser = new User
                {
                    Fname = "عمر",
                    Lname = "حمد",
                    Email = "user@example.com",
                    UserName = "user@example.com",
                    PhoneNumber = "0590000000",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };
                var demoResult = await userManager.CreateAsync(demoUser, seedPassword);
                if (!demoResult.Succeeded)
                {
                    logger.LogError("تعذّر إنشاء الحساب التجريبي {Email}: {Errors}",
                        demoUser.Email, string.Join(", ", demoResult.Errors.Select(e => e.Description)));
                }
            }
        }

        private static async Task EnsureSeedUserAsync(
            UserManager<User> userManager,
            ILogger logger,
            string email,
            string password,
            string fname,
            string lname,
            string specialization,
            string photo,
            string roleClaimType)
        {
            if (await userManager.FindByEmailAsync(email) != null ||
                await userManager.FindByNameAsync(email) != null)
            {
                return;
            }

            var user = new User
            {
                Photo = photo,
                UserName = email,
                Email = email,
                Fname = fname,
                Lname = lname,
                Specialization = specialization
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogError("تعذّر إنشاء حساب البذر {Email}: {Errors}",
                    email, string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            List<Claim> claims = new()
            {
                new Claim(roleClaimType, "true"),
                new Claim("FirstName", user.Fname),
                new Claim("Image", user.Photo),
                new Claim("LastName", user.Lname),
                new Claim("Specialization", user.Specialization)
            };
            await userManager.AddClaimsAsync(user, claims);
        }
    }
}
